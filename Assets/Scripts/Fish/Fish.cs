using Globals;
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

        [Header("Scaling Animation")]
        [SerializeField] private float scaleAnimationDuration = 0.3f;
        [SerializeField] private Ease scaleAnimationEase = Ease.Linear;

        [Header("Global Vars")]
        [Tooltip("Read & Write Global Int - Assign only on the player's fish.")]
        [SerializeField] private GlobalInt playerScaleLevelReadAndWrite;

        private IMovementController movementController;

        private int currentScaleLevel = -1;
        private int currentPoints = 0;
        private bool hasInitialized = false;
        private bool isBeingEaten = false;

        private Tween scaleTween;

        /// <summary>
        /// How many points does this fish need to level up from the current scale level?
        /// </summary>
        public int CurrentLevelUpPoints => levelUpPoints[currentScaleLevel];

        /// <summary>
        /// The current scale level of the fish.
        /// </summary>
        public int CurrentScaleLevel => currentScaleLevel;

        /// <summary>
        /// A constant scale leveled fish can never grow in size.
        /// </summary>
        public bool IsScaleConstant => lockScaleLevel;

        /// <summary>
        /// The maximum scale level of this fish.
        /// </summary>
        public int MaxScaleLevel => scaleLevels.Count - 1;

        /// <summary>
        /// Event for when the <see cref="currentPoints"/> change.
        /// </summary>
        /// <remarks>
        /// Value is the new points.
        /// </remarks>
        public event Action<int> OnPointsChanged;

        /// <summary>
        /// Event for when the <see cref="currentScaleLevel"/> changes.
        /// </summary>
        /// <remarks>
        /// Value is the new level.
        /// </remarks>
        public event Action<int> OnScaleLevelChanged;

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

            // Set the flag. Used to determine whether or not we should animate a level up.
            hasInitialized = true;
        }

        private void Start()
        {
            // Invoke at Start() to give other scripts the time to subscribe to this
            // event and still receive the initial callback.
            OnScaleLevelChanged?.Invoke(currentScaleLevel);
        }

        /// <summary>
        /// Method to call when a <see cref="BiteZone"/> enters the collider of a <see cref="IConsumable"/>.
        /// </summary>
        /// <param name="consumable">The consumable to eat.</param>
        public void Eat(IConsumable consumable)
        {
            if (consumable.GetEaten(this))
            {
                AwardPoints(consumable.GetPoints());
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
            // The other fish either cannot eat us or we're already being eaten.
            // In either case, the attempt was unsuccessful.
            if (!CanEat(other, this) || isBeingEaten) return false;

            // Disable movement when we get eaten.
            movementController?.Disable();

            // Order the prey fish to consume this fish and then disable this fish and invoke the event.
            other.ConsumeObject(gameObject, () =>
            {
                OnFishEaten?.Invoke(this, other);
                gameObject.SetActive(false);
            });

            // Set the flag so no more than 1 fish can eat us at the same time.
            isBeingEaten = true;

            return true;
        }

        /// <summary>
        /// Scales <paramref name="obj"/> to 0 and moves it towards <see cref="consumptionTargetPoint"/>.
        /// Once that is done, it calls <paramref name="onComplete"/>.
        /// </summary>
        /// <param name="obj">The object to consume.</param>
        /// <param name="onComplete">The action to execute when the animation ends.</param>
        public void ConsumeObject(GameObject obj, Action onComplete)
        {
            // Animate the scale and the position and then run the callback.
            Tween.Scale(obj.transform, 0f, consumptionAnimationDuration * 0.95f);
            Tween.Position(obj.transform, consumptionTargetPoint.position,
                consumptionAnimationDuration, consumptionEase).OnComplete(onComplete);
        }

        /// <returns>The amount of points the fish earns by eating this consumable.</returns>
        public int GetPoints()
        {
            return points;
        }


        /// <summary>
        /// Awards this fish <paramref name="points"/> and levels up if needed.
        /// Also invokes the <see cref="OnPointsChanged"/> event.
        /// </summary>
        /// <param name="points">The points to add.</param>
        public void AwardPoints(int points)
        {
            // Invalid points, skip.
            if (points <= 0) return;

            currentPoints += points;
            CheckLevelUp();

            OnPointsChanged?.Invoke(currentPoints);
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
                LevelUp();
            }
        }

        /// <summary>
        /// Attempts to raise the <see cref="currentScaleLevel"/> by one and apply it.
        /// </summary>
        public void LevelUp()
        {
            SetScaleLevel(currentScaleLevel + 1);
            currentPoints = 0;

            OnPointsChanged?.Invoke(currentPoints);
            OnScaleLevelChanged?.Invoke(currentScaleLevel);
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

            // Check if we're applying the scale for the first time.
            if (hasInitialized)
            {
                // If we have initialized, complete any previous scale animations and start a new one.
                if (scaleTween.isAlive) scaleTween.Complete();
                scaleTween = Tween.Scale(transform, scale, scaleAnimationDuration, scaleAnimationEase);
            }
            else
            {
                // If haven't yet completed initialization, apply a uniform scale directly.
                transform.localScale = new(scale, scale, scale);
            }
        }

        /// <summary>
        /// Updates the <see cref="currentScaleLevel"/> and applies it.
        /// </summary>
        /// <param name="index">The new scale level index.</param>
        private void SetScaleLevel(int index)
        {
            currentScaleLevel = index;
            
            // Clamp the scale level.
            if (currentScaleLevel < 0) currentScaleLevel = 0;
            if (currentScaleLevel >= scaleLevels.Count) currentScaleLevel = scaleLevels.Count - 1;

            ApplyScaleLevel(currentScaleLevel);

            // Set the global var - only if one exists.
            if (playerScaleLevelReadAndWrite) playerScaleLevelReadAndWrite.value = currentScaleLevel;
        }

        /// <summary>
        /// Rescales the fish. Useful if you want to respawn a dead fish.
        /// </summary>
        public void Rescale()
        {
            SetScaleLevel(currentScaleLevel);
        }

        /// <summary>
        /// Reset any flag that may have been set, so the fish acts like it's brand new.
        /// </summary>
        public void ResetStatus()
        {
            isBeingEaten = false;
        }

        /// <summary>
        /// Resets the <see cref="currentPoints"/> to 0, but stays on the same level.
        /// </summary>
        public void ResetPoints()
        {
            currentPoints = 0;
            OnPointsChanged?.Invoke(currentPoints);
        }

        /// <summary>
        /// Convenience method that calls <see cref="Rescale"/>, <see cref="ResetStatus"/>
        /// and <see cref="ResetPoints"/> on this <see cref="Fish"/>.
        /// </summary>
        public void Respawn()
        {
            Rescale();
            ResetStatus();
            ResetPoints();
        }
    }
}
