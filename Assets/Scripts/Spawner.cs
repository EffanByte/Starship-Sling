using UnityEngine;

public class Spawner : MonoBehaviour
{
    public float speed = 20f; // Speed at which the object moves up
    public Transform player; // Reference to the player object
    public GameObject obstaclePrefab; // Reference to the obstacle prefab
    public GameObject coinPrefab;
    public GameObject minePrefab;
    public GameObject[] backgroundPrefabs; // Array of background prefabs

    private bool isPaused;
    private float nextObstacleSpawn; // Y position at which to spawn the next obstacle
    private float nextMineSpawn;
    private float nextCoinSpawnY; // Y position at which to spawn the next set of coins
    private float nextBackgroundSpawnY; // Y position at which to spawn the next background
    private float minX;
    private float maxX;
    private float minXForbidden;
    private float maxXForbidden;
    private BoxCollider boxCollider;
    private float yVariation = 1f; // Y variation range for obstacle spawn
    private static int mineScore = 250;
    public static float obstacleDistance;
    public static float mineDistance;
    public static bool spawnSpikes;
    public static bool spawnObstacles;
    public static bool spawnMines;
    public static bool moveObstacles;
    public static bool moveMines;
    private float spawnRatio;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        if (boxCollider != null)
        {
            Bounds bounds = boxCollider.bounds;
            minX = bounds.min.x;
            maxX = bounds.max.x;
        }
        
        Spawner.spawnObstacles = true;
        Spawner.spawnMines = false;
        Spawner.moveObstacles = false;
        Spawner.moveMines = false;
        Spawner.spawnSpikes = false;
        Spawner.obstacleDistance = 12f;

        nextObstacleSpawn = transform.position.y + obstacleDistance; // Set the initial spawn Y position for obstacles
        nextCoinSpawnY = transform.position.y + 10f; // Set the initial spawn Y position for coins
        nextMineSpawn = transform.position.y + mineDistance;
        nextBackgroundSpawnY = transform.position.y + 100f; // Set the initial spawn Y position for background objects

        InvokeRepeating("SpawnObstacle", 0f, 0.5f);
        InvokeRepeating("StageCheck", 0f, 5f);
    }

    void Update()
    {
        if (player != null)
        {
            // Check if the spawner's Y position is higher than the player's Y position by 50 units
            if (transform.position.y > player.position.y + 50f)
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

                // Check if it's time to spawn the next set of coins
                if (transform.position.y >= nextCoinSpawnY)
                {
                    SpawnCoins(transform.position.y); // Call the function with the current Y position
                    nextCoinSpawnY += 15f; // Update the next spawn Y position for coins
                }

                // Check if it's time to spawn the next background object
                if (transform.position.y >= nextBackgroundSpawnY)
                {
                    SpawnBackgroundObject();
                    nextBackgroundSpawnY += 100f; // Update the next spawn Y position for background objects
                }

                SpawnObstacle();
            }
        }
    }

    void SpawnObstacle()
    {
        // Generate a random X position within the specified bounds
        float randomX = GenerateValidXPosition(minXForbidden - 0.5f, maxXForbidden + 0.5f);
        // Add variation to the Y position within the specified range

        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, transform.position.z);

        if (spawnObstacles && spawnMines)
        {
            if (nextObstacleSpawn < nextMineSpawn)
            {
                if (transform.position.y > nextObstacleSpawn)
                {
                    Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
                    nextObstacleSpawn += obstacleDistance;
                }
            }
            else if (nextMineSpawn <= nextObstacleSpawn)
            {
                if (transform.position.y > nextMineSpawn)
                {
                    Instantiate(minePrefab, spawnPosition, Quaternion.identity);
                    nextMineSpawn += mineDistance;
                }
            }
        }
        else if (spawnObstacles)
        {
            if (transform.position.y > nextObstacleSpawn)
            {
                Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
                nextObstacleSpawn += obstacleDistance;
            }
        }
        else if (spawnMines)
        {
            if (transform.position.y > nextMineSpawn)
            {
                Instantiate(minePrefab, spawnPosition, Quaternion.identity);
                nextMineSpawn += mineDistance;
            }
        }
    }

    void SpawnCoins(float spawnY)
    {
        Vector3[] pattern = GetPattern();
        minXForbidden = GetMinX(pattern);
        maxXForbidden = GetMaxX(pattern);
        for (int i = 0; i < pattern.Length; i++)
        {
            Vector3 position = pattern[i];
            // Calculate the spawn position for each coin in the pattern
            Vector3 spawnPosition = new Vector3(
                transform.position.x + position.x,
                spawnY + position.y,
                transform.position.z // Keep Z position constant
            );

            // Ensure the spawn position is within the bounds
            spawnPosition.x = Mathf.Clamp(spawnPosition.x, minX, maxX);
            // Instantiate the coin prefab at the calculated position
            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        }
    }

    void SpawnBackgroundObject()
    {
        // Randomly select a background prefab
        int randomIndex = Random.Range(0, backgroundPrefabs.Length);
        GameObject backgroundPrefab = backgroundPrefabs[randomIndex];

        // Calculate the spawn position for the background object
        Vector3 spawnPosition = new Vector3(transform.position.x, nextBackgroundSpawnY, transform.position.z);

        // Instantiate the background prefab at the calculated position
        Instantiate(backgroundPrefab, spawnPosition, Quaternion.identity);
    }
    Vector3[] GetPattern()
    {
        int patternIndex = UnityEngine.Random.Range(0, 7); // 0 to 6 for 5 patterns
        switch (patternIndex)
        {
            case 0:
                return straightLinePattern;
            case 1:
                return diagonalRight;
            case 2:
                return diagonalLeft;
            case 3:
                return leftCenter;
            case 4:
                return rightCenter;
            case 5:
                return leftStraight;
            case 6:
                return rightStraight;
            default:
                return straightLinePattern; // Default to straight line
        }
    }

    // Patterns
    private Vector3[] straightLinePattern = new Vector3[5]
    {
        new Vector3(0, -5 + 5, 0),  // 0, 0, 0
        new Vector3(0, -2.5f + 5, 0), // 0, 2.5, 0
        new Vector3(0, 0 + 5, 0),    // 0, 5, 0
        new Vector3(0, 2.5f + 5, 0), // 0, 7.5, 0
        new Vector3(0, 5f + 5, 0)    // 0, 10, 0
    };

    private Vector3[] diagonalRight = new Vector3[5]
    {
        new Vector3(0, -5 + 5, 0),    // 0, 0, 0
        new Vector3(0, -2.5f + 5, 0), // 0, 2.5, 0
        new Vector3(0, 0 + 5, 0),     // 0, 5, 0
        new Vector3(1.5f, 2.5f + 5, 0), // 2.5, 7.5, 0
        new Vector3(3f, 5f + 5, 0)    // 3, 10, 0
    };

    private Vector3[] diagonalLeft = new Vector3[5]
    {
        new Vector3(0, -5 + 5, 0),    // 0, 0, 0
        new Vector3(0, -2.5f + 5, 0), // 0, 2.5, 0
        new Vector3(0, 0 + 5, 0),     // 0, 5, 0
        new Vector3(-1.5f, 2.5f + 5, 0), // -2.5, 7.5, 0
        new Vector3(-3f, 5f + 5, 0)   // -3, 10, 0
    };

    private Vector3[] leftCenter = new Vector3[5]
    {
        new Vector3(-5f, -5 + 5, 0),    // -3, 0, 0
        new Vector3(-5f, -2.5f + 5, 0), // -3, 2.5, 0
        new Vector3(-5f, 0 + 5, 0),     // -3, 5, 0
        new Vector3(-3.5f, 2.5f + 5, 0), // -1.5, 7.5, 0
        new Vector3(-2f, 5f + 5, 0)    // 0, 10, 0
    };

    private Vector3[] rightCenter = new Vector3[5]
    {
        new Vector3(5f, -5 + 5, 0),    // 3, 0, 0
        new Vector3(5f, -2.5f + 5, 0), // 3, 2.5, 0
        new Vector3(5f, 0 + 5, 0),     // 3, 5, 0
        new Vector3(3.5f, 2.5f + 5, 0), // 1.5, 7.5, 0
        new Vector3(2, 5f + 5, 0)      // 0, 10, 0
    };

    private Vector3[] leftStraight = new Vector3[5]
    {
        new Vector3(-5f, -5 + 5, 0), // 3, 0, 0
        new Vector3(-5f, -2.5f + 5, 0), // 3, 2.5, 0
        new Vector3(-5f, 0 + 5, 0), // 3, 5, 0
        new Vector3(-5f, 2.5f + 5, 0), // 1.5, 7.5, 0
        new Vector3(-5f, 5f + 5, 0) // 0, 10, 0
    };
    private Vector3[] rightStraight = new Vector3[5]
    {
        new Vector3(5f -5 + 5, 0), // 3, 0, 0
        new Vector3(5f, -2.5f + 5, 0), // 3, 2.5, 0
        new Vector3(5f, 0 + 5, 0), // 3, 5, 0
        new Vector3(5f, 2.5f + 5, 0), // 1.5, 7.5, 0
        new Vector3(5f + 5, 0) // 0, 10, 0
    };

    
    public static float GetMinX(Vector3[] vectors)
    {
        if (vectors == null || vectors.Length == 0)
        {
            throw new System.ArgumentException("Array cannot be null or empty.");
        }

        float minX = vectors[0].x;

        foreach (Vector3 vector in vectors)
        {
            if (vector.x < minX)
            {
                minX = vector.x;
            }
        }

        return minX;
    }

    public static float GetMaxX(Vector3[] vectors)
    {
        if (vectors == null || vectors.Length == 0)
        {
            throw new System.ArgumentException("Array cannot be null or empty.");
        }

        float maxX = vectors[0].x;

        foreach (Vector3 vector in vectors)
        {
            if (vector.x > maxX)
            {
                maxX = vector.x;
            }
        }

        return maxX;
    }

    float GenerateValidXPosition(float minXForbidden, float maxXForbidden)
    {
        float randomX = 3f;
        bool isValidPosition = false;

        while (!isValidPosition)
        {
            randomX = UnityEngine.Random.Range(minX, maxX);
            if (randomX < minXForbidden || randomX > maxXForbidden)
            {
                isValidPosition = true;
            }
        }

        return randomX;
    }

    void StageCheck()
    {
        if (!spawnObstacles)
            nextObstacleSpawn = Difficulty.currentStage * 250 + 60;
        if (!spawnMines)
            nextMineSpawn = (Difficulty.currentStage) * 250 + 60;
    }
}