using Interfaces;
using System.Collections.Generic;
using UnityEngine;

namespace FishSystems
{
    /// <summary>
    /// This component describes a fish entity (whether player or enemy) in the game world.
    /// </summary>
    public class Fish : MonoBehaviour, IConsumable
    {
        [Header("Settings")]
        [SerializeField] private List<float> scaleLevels = new();
        [SerializeField] private int defaultScaleLevel = 0;

        private int currentScaleLevel = -1;

        private void Awake()
        {
            SetScaleLevel(defaultScaleLevel);
        }

        /// <summary>
        /// Method to call when a <see cref="BiteZone"/> enters the collider of another <see cref="Fish"/>.
        /// </summary>
        /// <param name="other">The fish to eat.</param>
        public void Eat(Fish other)
        {
            other.GetEaten(this);
        }

        /// <summary>
        /// Method to call when this fish gets eaten by another fish.
        /// </summary>
        /// <param name="other">The fish attempting to eat this instance.</param>
        public void GetEaten(Fish other)
        {
            if (!CanEat(other, this)) return;

            // Disable the game object. This will change in the future.
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Checks whether or not <paramref name="thisFish"/> can eat <paramref name="thatFish"/>. This is determined
        /// by the two instances' <see cref="currentScaleLevel"/>. Note that two fish at the same scale level can eat each other.
        /// </summary>
        /// <param name="thisFish">The fish attempting to eat another fish.</param>
        /// <param name="thatFish">The fish on the receiving end.</param>
        /// <returns>True if <paramref name="thisFish"/> can eat <paramref name="thatFish"/>, false otherwise.</returns>
        private bool CanEat(Fish thisFish, Fish thatFish)
        {
            return thisFish.currentScaleLevel >= thatFish.currentScaleLevel;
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
