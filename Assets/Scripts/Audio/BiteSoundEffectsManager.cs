using FishSystems;
using Interfaces;
using System.Collections.Generic;
using UnityEngine;
using Utilities;

namespace Audio
{
    /// <summary>
    /// This component is responsible for playing sound effects when the player's fish eats an <see cref="IConsumable"/>.
    /// </summary>
    public class BiteSoundEffectsManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private List<AudioClip> biteSoundEffects = new();
        [SerializeField] private Fish playerFish;

        [Header("Settings")]
        [SerializeField] private Vector2 biteVolumeRange = new(0.1f, 0.3f);
        [SerializeField] private Vector2 bitePitchRange = new(0.8f, 1.2f);

        private void OnEnable()
        {
            // Subscribe to events.
            Fish.OnFishEaten += OnAnyFishEaten;
        }

        private void OnDisable()
        {
            // Unsubscribe from events.
            Fish.OnFishEaten -= OnAnyFishEaten;
        }

        /// <summary>
        /// Callback method for when any fish <paramref name="victim"/> gets eaten by a another fish <paramref name="prey"/>.
        /// </summary>
        /// <param name="victim">The fish that got eaten.</param>
        /// <param name="prey">The fish that ate <paramref name="victim"/>.</param>
        private void OnAnyFishEaten(Fish victim, Fish prey)
        {
            // If the player is involved in any way.
            if (victim == playerFish || prey == playerFish)
            {
                PlayBiteSoundEffectAt(prey.transform.position);
            }
        }

        /// <summary>
        /// Plays a random sound effect at the given position.
        /// </summary>
        /// <param name="position">The world coordinates to play the sound.</param>
        private void PlayBiteSoundEffectAt(Vector3 position)
        {
            // Grab a random clip.
            AudioClip clip = GetRandomClip();

            // Skip action if we got no clip back.
            if (clip == null) return;

            // Get a random volume and pitch.
            float volume = GetRandomVolume();
            float pitch = GetRandomPitch();

            // Play the clip with a spatial blend of 1 and a doppler level of 0.
            AudioUtils.PlayClipAtPoint(clip, position, volume, pitch, 1f, 0f);
        }

        /// <returns>A random clip from the <see cref="biteSoundEffects"/> list or null if the list is empty.</returns>
        private AudioClip GetRandomClip()
        {
            if (biteSoundEffects.Count <= 0) return null;

            int index = Random.Range(0, biteSoundEffects.Count);
            return biteSoundEffects[index];
        }

        /// <returns>A random value between the x and the y component of the <see cref="biteVolumeRange"/> vector.</returns>
        private float GetRandomVolume()
        {
            return Random.Range(biteVolumeRange.x, biteVolumeRange.y);
        }

        /// <returns>A random value between the x and the y component of the <see cref="bitePitchRange"/> vector.</returns>
        private float GetRandomPitch()
        {
            return Random.Range(bitePitchRange.x, bitePitchRange.y);
        }
    }
}
