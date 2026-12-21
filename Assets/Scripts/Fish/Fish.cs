using System.Collections.Generic;
using UnityEngine;

namespace Fish
{
    /// <summary>
    /// This component describes a fish entity (whether player or enemy) in the game world.
    /// </summary>
    public class Fish : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private List<float> scaleLevels = new();

        private int currentScaleLevel = -1;

        private void Awake()
        {
            SetScaleLevel(0);
        }

        /// <summary>
        /// Applies a uniform scale. The scale is grabbed from the <paramref name="index"/> indexed
        /// item in <see cref="scaleLevels"/>.
        /// </summary>
        /// <param name="index">The index of the scale level inside of <see cref="scaleLevels"/>.</param>
        private void ApplyScaleLevel(int index)
        {
            // Do nothing if the index is out of bounds.
            if (index < 0 || index >= scaleLevels.Count) return;

            // Get the scale at index.
            float scale = scaleLevels[index];

            // Apply a uniform scale.
            transform.localScale = new(scale, scale, scale);
        }

        /// <summary>
        /// Updates the <see cref="currentScaleLevel"/> and applies it.
        /// </summary>
        /// <param name="index">The new scale level index.</param>
        private void SetScaleLevel(int index)
        {
            currentScaleLevel = index;
            ApplyScaleLevel(currentScaleLevel);
        }
    }
}
