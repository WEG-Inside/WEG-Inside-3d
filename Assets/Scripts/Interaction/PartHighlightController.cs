using UnityEngine;

namespace WegInside
{
    public sealed class PartHighlightController : MonoBehaviour
    {
        [SerializeField] Material highlightMaterial;
        MaterialPropertyBlock properties;

        internal void Apply(MotorPart part, MotorPart selected, MotorStateManager state, XRayController xray)
        {
            properties ??= new MaterialPropertyBlock();
            bool transparent = xray.SupportsTransparency && (state.Isolated
                ? part == selected && part.TranslucentWhenIsolated
                : state.XRay && part.IsExterior);
            part.SetAppearance(xray.TransparentMaterial,transparent,xray.Opacity,highlightMaterial,part == selected,properties);
        }
    }
}
