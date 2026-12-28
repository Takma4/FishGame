using Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    /// <summary>
    /// This component is responsible for moving the player in 2D space.
    /// </summary>
    public class PlayerMovement : MonoBehaviour, IMovementController
    {
        [Header("References")]
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Rigidbody2D rigidbody;

        [Header("Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float acceleration = 1f;
        [Tooltip("If checked, the sprite will flip on the X axis on the opposite moving direction.")]
        [SerializeField] private bool flipOrientation = false;
        [SerializeField] private int normalLayer = 3;
        [SerializeField] private int noBoundsCollisionLayer = 9;
        
        private Vector2 moveInput;
        private Vector2 moveDirection;
        private Vector2 targetDirection;
        private float currentSpeed;

        private bool movementPaused = false;

        private void Update()
        {
            GetInput();
            UpdateMoveDirection();
            UpdateSprite();
        }

        private void FixedUpdate()
        {
            Move();
        }

        /// <summary>
        /// Updates the <see cref="sprite"/>'s flip X property based on the move direction.
        /// </summary>
        private void UpdateSprite()
        {
            // Get the horizontal input.
            float horizontalInput = moveInput.x;

            // Get the correct flip X flag.
            // If flip orientation is false, then the spirte will be mirrored when moving left.
            // If flip orientation is true, then the spirte will be mirrored when moving right.
            bool flipX = !flipOrientation;
            
            // Update the flipX property of the sprite.
            if (horizontalInput < 0f) sprite.flipX = flipX;
            else if (horizontalInput > 0f) sprite.flipX = !flipX;
        }

        /// <summary>
        /// Moves the player towards the <see cref="moveDirection"/> at <see cref="currentSpeed"/> u/s
        /// using its <see cref="rigidbody"/>.
        /// </summary>
        private void Move()
        {
            // Calculate the acceleration/deceleration.
            CalculateCurrentSpeed();

            // Get the current position of the rigidbody.
            Vector3 currentPosition = rigidbody.position;

            // Calculate the next movement vector.
            Vector3 moveVector = currentSpeed * Time.fixedDeltaTime * moveDirection;

            // Move the rigidbody.
            rigidbody.MovePosition(currentPosition + moveVector);
        }

        /// <summary>
        /// Updates the <see cref="currentSpeed"/> based on the <see cref="moveInput"/> to give it
        /// an acceleration/deceleration feel.
        /// </summary>
        private void CalculateCurrentSpeed()
        {
            float targetSpeed = 0f;
            if (moveInput != Vector2.zero) targetSpeed = moveSpeed;

            currentSpeed = Mathf.SmoothStep(currentSpeed, targetSpeed, Time.fixedDeltaTime * acceleration);
        }

        /// <summary>
        /// Grabs the input from the user. Updates the <see cref="moveInput"/> vector.
        /// </summary>
        private void GetInput()
        {
            // When the movement is paused, input is always zero.
            if (movementPaused)
            {
                moveInput = Vector2.zero;
                return;
            }

            // Get the horizontal movement direction.
            float horizontal = 0f;
            if (Keyboard.current.aKey.isPressed) horizontal = -1f;
            if (Keyboard.current.dKey.isPressed) horizontal = 1f;

            // Get the vertical movement direction.
            float vertical = 0f;
            if (Keyboard.current.wKey.isPressed) vertical = 1f;
            if (Keyboard.current.sKey.isPressed) vertical = -1f;

            // Update the move vector. Movement input should be normalized to prevent
            // increased speed when moving diagonally.
            moveInput = new Vector2(horizontal, vertical).normalized;
        }

        /// <summary>
        /// Updates <see cref="targetDirection"/> to be equal to the <see cref="moveInput"/> if there is some input.
        /// Then, it moves <see cref="moveDirection"/> towards <see cref="targetDirection"/> over time. As such, this
        /// method should be called on a per-frame basis.
        /// </summary>
        private void UpdateMoveDirection()
        {
            if (moveInput != Vector2.zero)
            {
                targetDirection = moveInput;
                moveDirection = Vector2.Lerp(moveDirection, targetDirection, Time.deltaTime * acceleration);
            }
        }

        /// <summary>
        /// Enables the movement on this controller. Turns on the physics simulation.
        /// </summary>
        public void Enable()
        {
            movementPaused = false;
            rigidbody.simulated = true;

            // Set the layer of the player (the collider exists on the sprite)
            // to enable collisions with the world bounds.
            sprite.gameObject.layer = normalLayer;
        }

        /// <summary>
        /// Disables the movement on this controller. Turns off the physics simulation.
        /// </summary>
        public void Disable()
        {
            movementPaused = true;
            rigidbody.simulated = false;

            // Set the layer of the player (the collider exists on the sprite)
            // to avoid collisions with the world bounds.
            sprite.gameObject.layer = noBoundsCollisionLayer;
        }
    }
}
