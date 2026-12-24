using FishSystems;
using Interfaces;
using UnityEngine;

namespace Enemies
{
    /// <summary>
    /// This component is responsible for the movement of an enemy <see cref="Fish"/>.
    /// </summary>
    public class EnemyMovement : MonoBehaviour, IMovementController
    {
        [Header("References")]
        [SerializeField] private Rigidbody2D rigidbody;
        [SerializeField] private SpriteRenderer sprite;

        [Header("Settings")]
        [SerializeField] private float moveSpeed = 0.8f;
        [SerializeField] private float directionChangeInterval = 2f;

        private bool movementPaused = false;
        private Vector2 moveDirection;
        private float directionChangeTimer = 0f;

        private void Awake()
        {
            // Pick the first movement direction.
            PickNextDirection();
        }

        private void Reset()
        {
            // Auto-grab the reference.
            rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            // Don't do anything if the movement is paused.
            if (movementPaused) return;

            // Tick the timer.
            directionChangeTimer += Time.deltaTime;

            // If enough time has passed.
            if (directionChangeTimer > directionChangeInterval)
            {
                // Pick a movement direction and reset the timer.
                PickNextDirection();
                directionChangeTimer = 0f;
            }
        }

        private void FixedUpdate()
        {
            // Don't do anything if the movement is paused.
            if (movementPaused) return;

            // Calculate the movement vector.
            Vector2 moveVector = moveSpeed * Time.fixedDeltaTime * moveDirection;

            // Grab the current position of the rigidbody.
            Vector2 position = rigidbody.position;

            // Move the rigidbody.
            rigidbody.MovePosition(position + moveVector);
        }

        /// <summary>
        /// Picks a movement direction between (-1, -1) and (1, 1).
        /// </summary>
        private void PickNextDirection()
        {
            float x = Random.Range(-1f, 1f);
            float y = Random.Range(-1f, 1f);
            moveDirection = new(x, y);

            // Flip the sprite if moving left.
            sprite.flipX = x < 0f;
        }

        /// <summary>
        /// Enables the movement on this controller.
        /// </summary>
        public void Enable()
        {
            movementPaused = false;
            rigidbody.simulated = true;
        }

        /// <summary>
        /// Disables the movement on this controller.
        /// </summary>
        public void Disable()
        {
            movementPaused = true;
            rigidbody.simulated = false;
        }
    }
}
