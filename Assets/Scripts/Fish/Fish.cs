using Interfaces;
using PrimeTween;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FishSystems
{
    /// <summary>
    /// This component describes a fish entity (whether player or enemy) in the game world.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Fish : MonoBehaviour, IConsumable
    {
        /// <summary>
        /// Static event for when any fish gets eaten.
        /// </summary>
        /// <remarks>
        /// Value 1: The fish that got eaten.
        /// Value 2: The fish that ate fish 1.
        /// </remarks>
        public static event Action<Fish, Fish> OnFishEaten;

        [Header("Settings")]
        [Tooltip("How much points will the fish prey earn by eating this fish?")]
        [SerializeField] private int points = 10;
        [SerializeField] private List<float> scaleLevels = new();
        [SerializeField] private List<int> levelUpPoints = new();
        [SerializeField] private int defaultScaleLevel = 0;
        [SerializeField] private bool lockScaleLevel = false;

        [Header("Consumption")]
        [SerializeField] private Transform consumptionTargetPoint;
        [SerializeField] private float consumptionAnimationDuration = 1f;
        [SerializeField] private Ease consumptionEase = Ease.InOutSine;

        private IMovementController movementController;

        private int currentScaleLevel = -1;
        private int currentPoints = 0;

        private void Awake()
        {
            SetScaleLevel(defaultScaleLevel);

            if (!lockScaleLevel && (scaleLevels.Count != levelUpPoints.Count))
            {
                Debug.LogError($"The element count in Scale Levels and Level Up Points doesn't match for this fish ({name}). Expect errors.");
            }

            // Attempt to find a movement controller on this game object.
            movementController = GetComponent<IMovementController>();

            // Enable movement by default.
            movementController?.Enable();
        }

        /// <summary>
        /// Method to call when a <see cref="BiteZone"/> enters the collider of a <see cref="IConsumable"/>.
        /// </summary>
        /// <param name="consumable">The consumable to eat.</param>
        public void Eat(IConsumable consumable)
        {
            if (consumable.GetEaten(this))
            {
                currentPoints += consumable.GetPoints();
                CheckLevelUp();
            }
        }

        /// <summary>
        /// Method to call when this fish gets eaten by another fish.
        /// </summary>
        /// <param name="other">The fish attempting to eat this instance.</param>
        /// <returns>
        /// True if the attempt was successful, false otherwise.
        /// </returns>
        public bool GetEaten(Fish other)
        {
            if (!CanEat(other, this)) return false;

            // Disable movement when we get eaten.
            movementController?.Disable();

            // Animate the scale and the position and then disable this game object.
            Tween.Scale(transform, 0f, consumptionAnimationDuration * 0.95f);
            Tween.Position(transform, other.consumptionTargetPoint.position, 
                consumptionAnimationDuration, consumptionEase)
                .OnComplete(() =>
                {
                    // Invoke the event.
                    OnFishEaten?.Invoke(this, other);

                    gameObject.SetActive(false);
                });

            return true;
        }

        /// <returns>The amount of points the fish earns by eating this consumable.</returns>
        public int GetPoints()
        {
            return points;
        }

        /// <summary>
        /// Checks whether or not we have enough <see cref="currentPoints"/> to level up and upgrades if
        /// that is the case.
        /// </summary>
        private void CheckLevelUp()
        {
            // Don't perform any checks if the scale level os locked.
            if (lockScaleLevel) return;

            // Grab the points required to level up in the current stage.
            int pointsToLevelUp = levelUpPoints[currentScaleLevel];

            // If we have enough points, level up.
            if (currentPoints >= pointsToLevelUp)
            {
                SetScaleLevel(currentScaleLevel + 1);
            }
        }

        /// <summary>
        /// Checks whether or not <paramref name="thisFish"/> can eat <paramref name="thatFish"/>. This is determined
        /// by the two instances' <see cref="currentScaleLevel"/>. Note that two fish at the same scale level cannot eat each other.
        /// </summary>
        /// <param name="thisFish">The fish attempting to eat another fish.</param>
        /// <param name="thatFish">The fish on the receiving end.</param>
        /// <returns>True if <paramref name="thisFish"/> can eat <paramref name="thatFish"/>, false otherwise.</returns>
        public bool CanEat(Fish thisFish, Fish thatFish)
        {
            return thisFish.currentScaleLevel > thatFish.currentScaleLevel;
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
