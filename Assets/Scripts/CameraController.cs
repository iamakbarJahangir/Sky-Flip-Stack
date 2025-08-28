using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    public float smoothSpeed = 2f;
    public float yOffset = 5f;

    private float targetY;
    private float initialX;
    private float initialZ;

    void Start()
    {
        // Store initial X and Z positions (these will never change)
        initialX = transform.position.x;
        initialZ = transform.position.z;
        targetY = transform.position.y;

        Debug.Log($"Camera initialized at: X={initialX}, Y={targetY}, Z={initialZ}");
    }

    void LateUpdate()
    {
        // Only move Y, keep X and Z completely fixed
        Vector3 desiredPosition = new Vector3(
            initialX,  // Always use initial X (never changes)
            targetY,   // Only Y changes
            initialZ   // Always use initial Z (never changes)
        );

        // Smooth movement only on Y axis
        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.position = smoothedPosition;
    }

    public void MoveToTarget(float platformY)
    {
        // Only update Y target, X and Z remain constant
        targetY = platformY + yOffset;
        Debug.Log($"Camera target Y updated to: {targetY}");
    }

    public void MoveUp()
    {
        // Simple upward movement
        targetY += 0.5f;
    }

    public void ResetCamera()
    {
        // Reset to initial position
        transform.position = new Vector3(initialX, transform.position.y, initialZ);
        targetY = transform.position.y;
    }
}