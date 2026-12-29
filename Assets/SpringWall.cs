using UnityEngine;

public class SpringWall : MonoBehaviour
{
    public float springConstant = 10f; // Stiffness of the spring
    public float damping = 1f; // Damping to reduce oscillation
    public float restLength = 1f; // Rest length of the spring
    public float rotationDuration = 0.15f; // Duration for the rotation

    private Rigidbody playerRb;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody != null)
        {
            playerRb = collision.rigidbody;
            StartCoroutine(HandleSpringCollision(collision.contacts[0].point, collision.contacts[0].normal));
        }
    }

    private System.Collections.IEnumerator HandleSpringCollision(Vector3 contactPoint, Vector3 contactNormal)
    {
        // Rotate the player to align with the collision normal
        yield return RotatePlayer(playerRb.transform, -contactNormal, rotationDuration);

        Vector3 displacement = playerRb.position - contactPoint;
        float currentLength = displacement.magnitude;
        Vector3 direction = displacement.normalized;

        // Hooke's law force
        Vector3 springForce = -springConstant * (currentLength - restLength) * direction;
        
        // Damping force
        Vector3 dampingForce = -damping * playerRb.linearVelocity;

        // Apply forces
        playerRb.AddForce(springForce + dampingForce, ForceMode.Impulse);

        // Reflect the player's velocity
        Vector3 reflectedVelocity = Vector3.Reflect(playerRb.linearVelocity, contactNormal);
        playerRb.linearVelocity = reflectedVelocity * 1f; // Adjust intensity if needed

        // Wait a moment to simulate the spring effect
        yield return new WaitForSeconds(0.1f); // Adjust this delay if needed

        // Optionally, you could stop applying spring force after a delay
        playerRb.linearVelocity = reflectedVelocity; // Reset to reflection if needed
    }

    private System.Collections.IEnumerator RotatePlayer(Transform playerTransform, Vector3 direction, float duration)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Quaternion initialRotation = playerTransform.rotation;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            playerTransform.rotation = Quaternion.Slerp(initialRotation, targetRotation, t / duration);
            yield return null;
        }

        playerTransform.rotation = targetRotation;
    }
}
