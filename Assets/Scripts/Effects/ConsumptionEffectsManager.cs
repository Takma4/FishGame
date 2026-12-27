using FishSystems;
using Pools;
using UnityEngine;

namespace Effects
{
    /// <summary>
    /// This component is responsible for playing particle effects when any fish eats another fish.
    /// Uses a <see cref="ParticleSystemPool"/> to efficiently manage particle effects.
    /// </summary>
    public class ConsumptionEffectsManager : MonoBehaviour
    {
        [SerializeField] private ParticleSystemPool effectPool;

        private void OnEnable()
        {
            // Subscribe to event.
            Fish.OnFishEaten += OnAnyFishEaten;
        }

        private void OnDisable()
        {
            // Unsubscribe to event.
            Fish.OnFishEaten -= OnAnyFishEaten;
        }

        /// <summary>
        /// Callback method for when any fish <paramref name="victim"/> is eaten by another fish <paramref name="prey"/>.
        /// </summary>
        /// <param name="victim">The fish that got eaten.</param>
        /// <param name="prey">The fish that ate <paramref name="victim"/>.</param>
        private void OnAnyFishEaten(Fish victim, Fish prey)
        {
            // Grab a particle effect from the pool.
            ParticleSystem ps = effectPool.Get();

            // Set the particle to play at the last position of the victim.
            ps.transform.position = victim.transform.position;

            // Play the particle. Will automatically return to pool
            // if there is a ReturnParticleToPool component attached.
            ps.Play();
        }
    }
}
