using Interfaces;
using UnityEngine;

namespace FishSystems
{
    /// <summary>
    /// This component describes the bite zone trigger used to determine if a fish should
    /// eat something.
    /// </summary>
    public class BiteZone : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Fish fish;
        [SerializeField] private SpriteRenderer fishSprite;

        private bool previousOrientation = false;

        private void Start()
        {
            CheckInitialOrientation();
        }

        private void Reset()
        {
            // Auto-grab the references if possible.
            fishSprite = GetComponentInParent<SpriteRenderer>();
            fish = GetComponentInParent<Fish>();
        }

        private void Update()
        {
            CheckOrientation();
        }

        /// <summary>
        /// Checks if the flipX property of the <see cref="fishSprite"/> has changed
        /// and flips this transform's horizontal position if it did.
        /// </summary>
        private void CheckOrientation()
        {
            // Get the value of the property now.
            bool newOrientation = fishSprite.flipX;

            // Check if it's not the same as the one in the previous frame.
            if (newOrientation != previousOrientation)
            {
                FlipZone();
            }

            // Update the current value.
            previousOrientation = newOrientation;
        }

        /// <summary>
        /// Initial check to correctly place the bite zone at startup.
        /// </summary>
        private void CheckInitialOrientation()
        {
            // Hold the flip X proprety value at start.
            previousOrientation = fishSprite.flipX;

            if (previousOrientation) FlipZone();
        }

        /// <summary>
        /// Multiplies the X component of the local position of this transform by -1.
        /// </summary>
        private void FlipZone()
        {
            float currentX = transform.localPosition.x;
            float newX = -currentX;

            transform.localPosition = new(newX, 0f, 0f);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // See if the bite zone detected a consumable.
            if (collision.attachedRigidbody.TryGetComponent(out IConsumable consumable))
            {
                // Attempt to eat said consumable.
                fish.Eat(consumable);
            }
        }
    }
}