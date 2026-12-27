using FishSystems;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// This component is responsible for displaying data from the player's fish to the UI.
    /// </summary>
    public class PlayerFishUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Fish fish;
        [SerializeField] private Slider progressBar;

        [Header("Animation Settings")]
        [SerializeField] private float animationDuration = 1f;
        [SerializeField] private Ease animationEase = Ease.InOutSine;

        private Tween lastAnimation;

        private void Awake()
        {
            // Subscribe to events.
            fish.OnPointsChanged += OnPointsChanged;
        }

        private void OnDestroy()
        {
            // Unsubscribe to events.
            fish.OnPointsChanged -= OnPointsChanged;
        }

        /// <summary>
        /// Callback method for when the progress points of the player's fish change.
        /// </summary>
        /// <param name="points">The new points.</param>
        private void OnPointsChanged(int points)
        {
            // Express the current points as a value between 0 and 1.
            float percentage = (float)points / fish.CurrentLevelUpPoints;

            // Stop any previous animations.
            if (lastAnimation.isAlive) lastAnimation.Stop();

            // Start a new animation.
            lastAnimation = Tween.UISliderValue(progressBar, percentage, animationDuration, animationEase);
        }
    }
}