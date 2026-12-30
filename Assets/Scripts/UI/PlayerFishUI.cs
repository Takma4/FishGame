using FishSystems;
using Game;
using PrimeTween;
using TMPro;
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
        [SerializeField] private TextMeshProUGUI livesText;
        [SerializeField] private TextMeshProUGUI scaleLevelText;

        [Header("Animation Settings")]
        [SerializeField] private float animationDuration = 1f;
        [SerializeField] private Ease animationEase = Ease.InOutSine;

        private Tween lastAnimation;

        private void Awake()
        {
            // Subscribe to events.
            fish.OnPointsChanged += OnPointsChanged;
            fish.OnScaleLevelChanged += OnScaleLevelChanged;
            GameManager.OnLivesChanged += OnLivesChanged;
        }

        private void OnDestroy()
        {
            // Unsubscribe from events.
            fish.OnPointsChanged -= OnPointsChanged;
            fish.OnScaleLevelChanged -= OnScaleLevelChanged;
            GameManager.OnLivesChanged -= OnLivesChanged;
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

        /// <summary>
        /// Callback method for when the player's lives amount changes.
        /// </summary>
        /// <param name="lives">The current lives.</param>
        private void OnLivesChanged(int lives)
        {
            livesText.SetText("<u>Lives:</u> x{0}", lives);
        }

        /// <summary>
        /// Callback method for when <see cref="fish"/>'s scale level changes.
        /// </summary>
        /// <param name="level">The new scale level.</param>
        private void OnScaleLevelChanged(int level)
        {
            scaleLevelText.SetText("{0}/{1}", level, fish.MaxScaleLevel);
        }
    }
}