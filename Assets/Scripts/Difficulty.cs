using UnityEngine;

public class Difficulty : MonoBehaviour
{
    private int stage1Score = 0;
    private int stage2Score = 250;
    private int stage3Score = 500;
    private int stage4Score = 750;
    private int stage5Score = 1000;
    private int stage6Score = 1250;
    private int stage7Score = 1500;
    private int stage8Score = 1750;
    private int stage9Score = 2000;
    private int stage10Score = 2250;
    public BackgroundChanger backgroundChanger; // Reference to the BackgroundChanger script

    public static int currentStage = 1;

    void Start()
    {
        //InvokeRepeating("DifficultyHandler", 0f, 0.5f);
    }

    public void Update()
    {
        int newStage = GetCurrentStage();
        if (newStage != currentStage)
        {
            currentStage = newStage;
            backgroundChanger.UpdateBackgroundForStage(currentStage); // Notify background changer
        }

        switch (currentStage)
        {
            case 10:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = true;
                Spawner.moveObstacles = true;
                Spawner.moveMines = true;
                Spawner.spawnSpikes = true;
                Spawner.obstacleDistance = 8.5f;
                Spawner.mineDistance = 45;
                break;

            case 9:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = true;
                Spawner.moveObstacles = true;
                Spawner.moveMines = true;
                Spawner.spawnSpikes = false;
                Spawner.obstacleDistance = 8.5f;
                Spawner.mineDistance = 45;
                break;

            case 8:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = false;
                Spawner.moveObstacles = true;
                Spawner.moveMines = false;
                Spawner.spawnSpikes = true;
                Spawner.obstacleDistance = 8.5f;
                break;

            case 7:
                Spawner.spawnObstacles = false;
                Spawner.spawnMines = true;
                Spawner.moveObstacles = false;
                Spawner.moveMines = true;
                Spawner.spawnSpikes = false;
                Spawner.mineDistance = 16f;
                break;

            case 6:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = false;
                Spawner.moveObstacles = false;
                Spawner.moveMines = false;
                Spawner.spawnSpikes = true;
                Spawner.obstacleDistance = 8.5f;
                break;

            case 5:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = true;
                Spawner.moveObstacles = true;
                Spawner.moveMines = true;
                Spawner.spawnSpikes = false;
                Spawner.obstacleDistance = 9f;
                Spawner.mineDistance = 50f;
                break;

            case 4:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = false;
                Spawner.moveObstacles = true;
                Spawner.moveMines = false;
                Spawner.spawnSpikes = false;
                Spawner.obstacleDistance = 9f;
                break;

            case 3:
                Spawner.spawnObstacles = false;
                Spawner.spawnMines = true;
                Spawner.moveObstacles = false;
                Spawner.moveMines = false;
                Spawner.spawnSpikes = true;
                Spawner.mineDistance = 15f;
                break;

            case 2:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = true;
                Spawner.moveObstacles = false;
                Spawner.moveMines = false;
                Spawner.spawnSpikes = false;
                Spawner.obstacleDistance = 10f;
                Spawner.mineDistance = 50f;
                break;

            case 1:
                Spawner.spawnObstacles = true;
                Spawner.spawnMines = false;
                Spawner.moveObstacles = false;
                Spawner.moveMines = false;
                Spawner.spawnSpikes = false;
                Spawner.obstacleDistance = 12f;
                break;
        }
    }

    private int GetCurrentStage()
    {
        if (Player.score >= stage10Score)
        {
            return 10;
        }
        if (Player.score >= stage9Score)
        {
            return 9;
        }
        if (Player.score >= stage8Score)
        {
            return 8;
        }
        if (Player.score >= stage7Score)
        {
            return 7;
        }
        if (Player.score >= stage6Score)
        {
            return 6;
        }
        if (Player.score >= stage5Score)
        {
            return 5;
        }
        if (Player.score >= stage4Score)
        {
            return 4;
        }
        if (Player.score >= stage3Score)
        {
            return 3;
        }
        if (Player.score >= stage2Score)
        {
            return 2;
        }
        if (Player.score >= stage1Score)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }
}
