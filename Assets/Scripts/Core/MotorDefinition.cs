using System;
using System.Collections.Generic;
using UnityEngine;

namespace WegInside
{
    [CreateAssetMenu(menuName = "WEG Inside/Definição de motor")]
    public sealed class MotorDefinition : ScriptableObject
    {
        [SerializeField] string id, displayName, productLine, category;
        [SerializeField, TextArea] string description, technicalFeatures, educationalNote;
        [SerializeField] GameObject prefab;
        [SerializeField] Vector3 placement = new(0,1.343f,0);
        [SerializeField] Vector2 homeAngles = new(36,23), zoomLimits = new(.4f,2.2f);
        [SerializeField] float explosionTime = 1.35f, explodedYaw = 22f, rotationRate = 220f, xRayOpacity = .18f;
        [SerializeField] string[] rotorOccluders = { "stator" };
        [SerializeField] string[] references = Array.Empty<string>();

        public string Id => id;
        public string DisplayName => displayName;
        public string ProductLine => productLine;
        public string Category => category;
        public string Description => description;
        public string TechnicalFeatures => technicalFeatures;
        public string EducationalNote => educationalNote;
        public GameObject Prefab => prefab;
        public Vector3 Placement => placement;
        public Vector2 HomeAngles => homeAngles;
        public Vector2 ZoomLimits => zoomLimits;
        public float ExplosionTime => explosionTime;
        public float ExplodedYaw => explodedYaw;
        public float RotationRate => rotationRate;
        public float XRayOpacity => xRayOpacity;
        public IReadOnlyList<string> References => references;
        // The prefab is the source of truth for the list and each part's explosion and appearance settings.
        public MotorPart[] GetComponents() => prefab ? prefab.GetComponentsInChildren<MotorPart>(true) : Array.Empty<MotorPart>();
        internal bool OccludesRotor(string partId) => rotorOccluders != null && Array.IndexOf(rotorOccluders,partId) >= 0;
        internal bool CanLoad => prefab && prefab.activeSelf && !string.IsNullOrWhiteSpace(displayName) &&
            float.IsFinite(placement.x) && float.IsFinite(placement.y) && float.IsFinite(placement.z) &&
            float.IsFinite(homeAngles.x) && homeAngles.y >= 2 && homeAngles.y <= 78 &&
            zoomLimits.x >= .25f && zoomLimits.x <= 1 && zoomLimits.y >= 1 && zoomLimits.y <= 3 &&
            explosionTime >= .2f && explosionTime <= 4 && explodedYaw >= -30 && explodedYaw <= 30 &&
            rotationRate >= 30 && rotationRate <= 540 && xRayOpacity >= .05f && xRayOpacity <= .55f;
    }
}
