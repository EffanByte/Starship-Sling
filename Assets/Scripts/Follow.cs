using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Reference to the player's Transform
    public float smoothSpeed = 0.1f; // Smoothing factor
    public Vector3 offset; // Initial offset between camera and player

    void Start()
    {
        offset = transform.position - player.position;
    }

    void LateUpdate()
    {
        // Only change the y-coordinate of the target position
        Vector3 targetPosition = new Vector3(transform.position.x, player.position.y + offset.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
    }
}

