using System;
using System.Collections.Generic;
using UnityEngine;

namespace WegInside
{
    [CreateAssetMenu(menuName = "WEG Inside/Catálogo de motores")]
    public sealed class MotorCatalog : ScriptableObject
    {
        [SerializeField] MotorDefinition[] motors = Array.Empty<MotorDefinition>();
        [SerializeField] string defaultId = "w22";
        public IReadOnlyList<MotorDefinition> Motors => motors;
        public string DefaultId => defaultId;

        public bool TryGet(string id, out MotorDefinition definition)
        {
            definition = null;
            if (string.IsNullOrWhiteSpace(id)) return false;
            foreach (var motor in motors)
            {
                if (!motor || !string.Equals(motor.Id,id,StringComparison.Ordinal)) continue;
                if (definition)
                {
                    definition = null;
                    return false;
                }
                definition = motor;
            }
            return definition;
        }
    }
}
