using UnityEngine;
using UnityEngine.InputSystem;

public class Opponent : MonoBehaviour
{
    private Vector2 _mousePosition;

    // The main camera in the scene. We'll cache this for performance.
    private Camera _mainCamera;

    /// <summary>
    /// Called when the script instance is being loaded.
    /// Used here to find and cache a reference to the main camera.
    /// </summary>  
    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    /// <summary>
    /// This function is automatically called by the PlayerInput component
    /// when the "Move" action is triggered.
    /// </summary>
    /// <param name="context">The context of the input action.</param>
    public void OnMove(InputAction.CallbackContext context)
    {
        // Read the mouse position from the input context.
        // The value is a Vector2 representing the screen coordinates of the mouse.
        _mousePosition = context.ReadValue<Vector2>();
    }

    /// <summary>
    /// Called every fixed framerate frame.
    /// This is the ideal place for physics-based updates.
    /// We use it here to update the sprite's position to avoid jitter.
    /// </summary>
    private void FixedUpdate()
    {
        // Convert the screen-space mouse position to a world-space position.
        // This is necessary because the sprite exists in world space.
        Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(_mousePosition);

        // We only want to update the X and Y coordinates.
        // The Z coordinate must be 0 to keep the sprite in the 2D plane.
        worldPosition.z = 0;
        Vector3 new_pos = new Vector3(transform.position.x, worldPosition.y, transform.position.z);
        // Set the sprite's new position.
        transform.position = new_pos;
    }
}
