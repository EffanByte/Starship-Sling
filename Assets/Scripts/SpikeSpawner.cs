using UnityEngine;

public class SpikeSpawner : MonoBehaviour
{
    public GameObject spikePrefab;  // Reference to the spike prefab
    public Transform player;        // Reference to the player
    public float speed = 10f;        // Speed of the spawner movement
    private bool isPaused = false;  // To track if the spawner should be paused
    private float lastSpawnY = 0f;  // Y position of the last spawn

    void Update()
    {
        if (player != null)
        {
            // Check if the spawner's Y position is higher than the player's Y position by 50 units
            if (transform.position.y > player.position.y + 40f)
            {
                isPaused = true;
            }
            else
            {
                isPaused = false;
            }

            // Move the spawner up if not paused
            if (!isPaused)
            {
                transform.position += Vector3.up * speed;

                // Check if the spawner has moved 30 units since the last spawn
                if (transform.position.y - lastSpawnY >= 25f && Spawner.spawnSpikes)
                {
                    SpawnSpike();
                    lastSpawnY = transform.position.y;  // Update the last spawn Y position
                }
            }
        }
    }

    void SpawnSpike()
    {
        // Randomly decide whether to spawn on the left or right wall
        int randomValue = Random.Range(0, 4);

        Vector3 spawnPosition;

        if (randomValue == 0)
        {
            // Left wall
            spawnPosition = new Vector3(-5f, transform.position.y, transform.position.z);
            Instantiate(spikePrefab, spawnPosition, Quaternion.Euler(0, 270, 0));
        }
        else if (randomValue == 1)
        {
            // Right wall
            spawnPosition = new Vector3(5f, transform.position.y, transform.position.z);
            Instantiate(spikePrefab, spawnPosition, Quaternion.Euler(0, 90, 0));
        }
    }
}
