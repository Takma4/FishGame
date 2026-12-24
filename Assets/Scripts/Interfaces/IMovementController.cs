namespace Interfaces
{
    /// <summary>
    /// An interface for every script that manages the movement of a game object.
    /// </summary>
    public interface IMovementController
    {
        /// <summary>
        /// Enable the movement on this controller.
        /// </summary>
        public void Enable();

        /// <summary>
        /// Disable the movement on this controller.
        /// </summary>
        public void Disable();
    }
}
