using UnityEngine;

public class OxygenSpawner : MonoBehaviour
{
    public GameObject oxygenPrefab;  // Reference to the oxygen prefab
    public Transform player;         // Reference to the player
    public float speed = 10f;         // Speed of the spawner movement
    private bool isPaused = false;   // To track if the spawner should be paused
    private float lastSpawnY = 0f;   // Y position of the last spawn
    public int maxAttempts = 10;      // Max attempts to find a free spot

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

                // Check if the spawner has moved 35 units since the last spawn
                if (transform.position.y - lastSpawnY >= 35f)
                {
                    SpawnOxygen();
                    lastSpawnY = transform.position.y;  // Update the last spawn Y position
                }
            }
        }
    }

    void SpawnOxygen()
    {
        Vector3 spawnPosition = Vector3.zero;
        bool positionFound = false;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Randomize the x position between -3 and 3
            float randomX = Random.Range(-3f, 3f);
            spawnPosition = new Vector3(randomX, transform.position.y - 1.5f, transform.position.z);

            // Define a box at the potential spawn position
            Vector3 boxSize = new Vector3(2f, 2.5f, 2f);

            // Check if the box overlaps with any other colliders
            Collider[] hitColliders = Physics.OverlapBox(spawnPosition, boxSize / 2);

            // If no overlap, we found a valid position
            if (hitColliders.Length == 0)
            {
                positionFound = true;
                break;
            }
        }

        // If a valid position was found, instantiate the oxygen prefab
        if (positionFound)
        {
            Instantiate(oxygenPrefab, spawnPosition, Quaternion.identity);
        }
    }
}

