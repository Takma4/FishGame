using FishSystems;
using Globals;
using TMPro;
using UnityEngine;

namespace Utilities
{
    /// <summary>
    /// This component displays the current scale level of a given fish to the UI.
    /// It also colors the text depending on the scale level of the fish relative to the player.
    /// </summary>
    public class ScaleLevelDisplay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI scaleNumberText;
        [SerializeField] private GlobalInt playerScaleLevelReadOnly;
        [SerializeField] private Fish fish;

        [Header("Settings")]
        [Tooltip("The color of the text when the scale level is lower than the player's")]
        [SerializeField] private Color victimColor;
        [Tooltip("The color of the text when the scale level is the same as the player's")]
        [SerializeField] private Color normalColor;
        [Tooltip("The color of the text when the scale level is higher than the player's")]
        [SerializeField] private Color preyColor;

        private void Reset()
        {
            // Attempt to auto-grab the references.
            scaleNumberText = GetComponentInChildren<TextMeshProUGUI>();
            fish = GetComponent<Fish>();
        }

        private void Start()
        {
            // Set the initial scale level number.
            SetScaleLevelNumber();
        }

        private void Update()
        {
            // Update every frame.
            SetScaleLevelNumber();
        }

        /// <summary>
        /// Updates the <see cref="scaleNumberText"/>. It colors the text by comparing the scale level of the
        /// <see cref="fish"/> to the scale level stored inside <see cref="playerScaleLevelReadOnly"/>.
        /// It skips any action if any of the following are missing:
        /// <list type="bullet">
        /// <item><see cref="playerScaleLevelReadOnly"/></item>
        /// <item><see cref="fish"/></item>
        /// <item><see cref="scaleNumberText"/></item>
        /// </list>
        /// </summary>
        private void SetScaleLevelNumber()
        {
            // Return early to avoid NullReferenceExceptions.
            if (playerScaleLevelReadOnly == null || fish == null || scaleNumberText == null) return;

            // Get the player's level from the global int.
            int playerLevel = playerScaleLevelReadOnly.value;

            // Get this fish's level.
            int fishLevel = fish.CurrentScaleLevel;
            
            // Calculat the target color by comparing playerLevel with fishLevel.
            Color targetColor;
            if (fishLevel > playerLevel) targetColor = preyColor;
            else if (fishLevel < playerLevel) targetColor = victimColor;
            else targetColor = normalColor;

            // Set the text and color.
            scaleNumberText.SetText("{0}", fishLevel);
            scaleNumberText.color = targetColor;
        }
    }
}
