using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BottomWallController : MonoBehaviour
{
    public Transform player;
    public Player Player;
    public Rigidbody playerRb;
    public float minSpeed = 3f; // The minimum speed threshold for the player
    public float catchupSpeed = 2f; // Speed at which wall catches up to the player
    public float returnSpeed = 0.5f; // Speed at which the wall returns to its original position
    public float offsetY = -1; // Offset below the player
    private bool isStarting;
    private Rigidbody bottomWallRb;
    
    
    
    private void Start()
    {
        bottomWallRb = GetComponent<Rigidbody>();

        
    }

    private void FixedUpdate()
    {
        float playerSpeed = Mathf.Abs(playerRb.linearVelocity.y);
        float desiredYPosition;

        if (playerSpeed < minSpeed)
        {
            if (isStarting)
            {
                // Player's speed is below the minimum speed, catch up to the player
                desiredYPosition = player.position.y - offsetY;
                float currentYPosition = bottomWallRb.position.y;

                // Calculate the velocity required to move the bottom wall to the desired position
                float velocityY = (desiredYPosition - currentYPosition) * catchupSpeed;
                bottomWallRb.linearVelocity = new Vector3(0, velocityY, 0);
            }
        }
        else
        {
            isStarting = true;
            // Player's speed is above the minimum speed, slowly move the wall back to its original position
            desiredYPosition = player.position.y - offsetY;
            float currentYPosition = bottomWallRb.position.y;

            // Calculate the velocity required to move the bottom wall to the desired position
            float velocityY = (desiredYPosition - currentYPosition) * returnSpeed;
            bottomWallRb.linearVelocity = new Vector3(0, velocityY, 0);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
        if (other.CompareTag("Player"))
        {
            Player.extraLife = false;
            Player.Die();
        }

        if (other.CompareTag("Wall"))
            Destroy(other.gameObject, 20);
        else
        {
            Destroy(other.gameObject);
        }
    }
    


    
}