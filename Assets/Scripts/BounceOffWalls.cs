using UnityEngine;

public class BounceWall : MonoBehaviour
{
    public float bounceIntensity = 1f; // Intensity of the bounce
    public float rotationDuration = 0.15f; // Duration of rotation before and after the jump
    private Vector3 savedVelocity;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody != null)
        {
            Rigidbody playerRb = collision.rigidbody;
            if (Slingshot.usingSling)
                savedVelocity = playerRb.linearVelocity / 10f;
            else
            savedVelocity = playerRb.linearVelocity;
            // Pause the Rigidbody motion
            playerRb.Sleep();

            // Start the sequence to align, jump, and then reflect
            StartCoroutine(AlignAndReflect(playerRb, collision.contacts[0].normal, gameObject.tag));
        }
    }

    private System.Collections.IEnumerator AlignAndReflect(Rigidbody playerRb, Vector3 collisionNormal, string wallTag)
    {
        // Determine additional rotation based on wallTag
        float additionalRotation = 0f;

        if (wallTag == "left-wall")
        {
            additionalRotation = -30f; // Rotate clockwise
        }
        else if (wallTag == "right-wall")
        {
            additionalRotation = 30f; // Rotate counterclockwise
        }

        // Align the player to be perpendicular to the wall
        Vector3 direction = -collisionNormal;
        
        // Apply additional rotation to the direction vector
        Quaternion additionalRotationQuaternion = Quaternion.Euler(0, 0, additionalRotation);
        Vector3 rotatedDirection = additionalRotationQuaternion * direction;

        // Rotate the player to face the adjusted direction
        yield return RotatePlayer(playerRb.transform, rotatedDirection, rotationDuration);

        // Reflect the player's velocity
        if (Slingshot.usingSling)
            savedVelocity = playerRb.linearVelocity / 10;
        Vector3 reflectedVelocity = Vector3.Reflect(savedVelocity, collisionNormal);
        playerRb.linearVelocity = reflectedVelocity * bounceIntensity;
        
        playerRb.WakeUp();
        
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
