using UnityEngine;

namespace Pools
{
    /// <summary>
    /// This component sends this particle back to its pool when it stops.
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class ReturnParticleToPool : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particle;

        private ParticleSystemPool pool;

        private void Reset()
        {
            // Auto-grab the reference.
            particle = GetComponent<ParticleSystem>();
        }

        /// <summary>
        /// Sets the pool reference to be used when the particle system stops.
        /// </summary>
        /// <param name="pool">The pool.</param>
        public void SetPool(ParticleSystemPool pool)
        {
            this.pool = pool;
        }

        private void OnParticleSystemStopped()
        {
            pool.Release(particle);
        }
    }
}
