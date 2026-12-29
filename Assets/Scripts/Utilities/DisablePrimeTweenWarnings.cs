using PrimeTween;
using UnityEngine;

namespace Utilities
{
    /// <summary>
    /// This component disables some of <see cref="PrimeTween"/>'s warnings.
    /// </summary>
    public class DisablePrimeTweenWarnings : MonoBehaviour
    {
        private void Awake()
        {
            PrimeTweenConfig.warnEndValueEqualsCurrent = false;
            PrimeTweenConfig.warnTweenOnDisabledTarget = false;
        }
    }
}
