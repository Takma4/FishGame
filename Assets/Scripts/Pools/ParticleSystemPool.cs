using UnityEngine;
using UnityEngine.Pool;

namespace Pools
{
    /// <summary>
    /// This component uses an <see cref="ObjectPool{T}"/> to more efficiently handle particle systems that spawn frequently.
    /// </summary>
    public class ParticleSystemPool : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ParticleSystem particlePrefab;

        [Header("Settings")]
        [SerializeField] private bool collectionCheck = true;
        [SerializeField] private int defaultCapacity = 10;
        [SerializeField] private int maxSize = 1000;

        private ObjectPool<ParticleSystem> pool;

        private void Awake()
        {
            pool = new(Create, OnGet, OnRelease, OnParticleDestroyed, collectionCheck, defaultCapacity, maxSize);
        }

        /// <summary>
        /// Grabs an item from the pool.
        /// </summary>
        /// <returns>The particle system obtained from the pool.</returns>
        public ParticleSystem Get()
        {
            return pool.Get();
        }

        /// <summary>
        /// Returns a particle system to the pool.
        /// </summary>
        /// <param name="particle">The particle to release.</param>
        public void Release(ParticleSystem particle)
        {
            pool.Release(particle);
        }

        /// <summary>
        /// Callback method for when the pool wants to create an instance.
        /// </summary>
        /// <returns>The new instance.</returns>
        private ParticleSystem Create()
        {
            ParticleSystem newPs = Instantiate(particlePrefab);

            return newPs;
        }

        /// <summary>
        /// Callback method for when someone calls <see cref="Get"/>.
        /// </summary>
        /// <param name="particle">The particle that was retrieved from the pool.</param>
        private void OnGet(ParticleSystem particle)
        {
            if (particle.TryGetComponent(out ReturnParticleToPool returnToPool))
            {
                returnToPool.SetPool(this);
            }

            particle.gameObject.SetActive(true);
        }

        /// <summary>
        /// Callback method for when someone calls <see cref="Release(ParticleSystem)"/>.
        /// </summary>
        /// <param name="particle">The particle to be released.</param>
        private void OnRelease(ParticleSystem particle)
        {
            particle.gameObject.SetActive(false);
        }

        /// <summary>
        /// Callback method for when the pool wants to destroy an instance.
        /// </summary>
        /// <param name="particle">The particle to destroy.</param>
        private void OnParticleDestroyed(ParticleSystem particle)
        {
            Destroy(particle.gameObject);
        }
    }
}
