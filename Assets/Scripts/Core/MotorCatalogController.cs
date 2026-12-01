using System;
using UnityEngine;

namespace WegInside
{
    [DisallowMultipleComponent, RequireComponent(typeof(MotorController))]
    public sealed class MotorCatalogController : MonoBehaviour
    {
        [SerializeField] MotorCatalog catalog;
        MotorController experience;
        Transform original, active, staging;
        MotorDefinition originalDefinition;

        public MotorCatalog Catalog => catalog;
        public MotorDefinition ActiveDefinition { get; private set; }
        public event Action MotorChanged;

        internal void Initialize(MotorController controller, Transform originalRoot)
        {
            experience = controller;
            original = active = originalRoot;
            if (!catalog || !catalog.TryGet(catalog.DefaultId,out var definition) || !definition.CanLoad) return;
            if (definition.Prefab.name == originalRoot.name) ActiveDefinition = originalDefinition = definition;
        }

        void Start()
        {
            if (!ActiveDefinition && catalog) TrySelect(catalog.DefaultId);
        }

        public bool TrySelect(string id)
        {
            if (!experience || !experience.IsReady || !catalog || !catalog.TryGet(id,out var definition) ||
                !definition.CanLoad) return false;
            if (definition == ActiveDefinition) return true;

            bool useOriginal = definition == originalDefinition && original;
            Transform candidate = useOriginal ? original : Stage(definition);
            if (!experience.TryReplace(candidate,definition))
            {
                if (!useOriginal) Destroy(candidate.gameObject);
                return false;
            }

            Transform previous = active;
            if (!useOriginal) candidate.SetParent(staging.parent,false);
            candidate.gameObject.SetActive(true);
            active = candidate;
            ActiveDefinition = definition;
            if (previous && previous != original) Destroy(previous.gameObject);
            experience.FinishReplacement();
            MotorChanged?.Invoke();
            return true;
        }

        Transform Stage(MotorDefinition definition)
        {
            if (!staging)
            {
                staging = new GameObject("Instância do catálogo").transform;
                if (original) staging.SetParent(original.parent,false);
                staging.gameObject.SetActive(false);
            }
            Transform candidate = Instantiate(definition.Prefab,staging,false).transform;
            candidate.name = definition.Prefab.name;
            candidate.gameObject.SetActive(false);
            candidate.localPosition = definition.Placement;
            return candidate;
        }

        void OnDestroy()
        {
            if (active && active != original) Destroy(active.gameObject);
            if (staging) Destroy(staging.gameObject);
        }
    }
}
