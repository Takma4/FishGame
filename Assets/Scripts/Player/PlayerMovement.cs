using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    /// <summary>
    /// This component is responsible for moving the player in 2D space.
    /// </summary>
    public class PlayerMovement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Rigidbody2D rigidbody;

        [Header("Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [Tooltip("If checked, the sprite will flip on the X axis on the opposite moving direction.")]
        [SerializeField] private bool flipOrientation = false;
        
        private Vector2 moveInput;

        private void Update()
        {
            GetInput();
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
        /// Moves the player towards the <see cref="moveInput"/> direction at <see cref="moveSpeed"/> u/s
        /// using its <see cref="rigidbody"/>.
        /// </summary>
        private void Move()
        {
            // Get the current position of the rigidbody.
            Vector3 currentPosition = rigidbody.position;

            // Calculate the next movement vector.
            Vector3 moveVector = moveSpeed * Time.fixedDeltaTime * moveInput;

            // Move the rigidbody.
            rigidbody.MovePosition(currentPosition + moveVector);
        }

        /// <summary>
        /// Grabs the input from the user. Updates the <see cref="moveInput"/> vector.
        /// </summary>
        private void GetInput()
        {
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
    }
}
