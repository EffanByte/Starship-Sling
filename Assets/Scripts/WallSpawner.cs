using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    public GameObject walls;
    Vector3 nextSpawnPoint;
    Vector3 anotherSpawnPoint;
    public void SpawnTile()
    {
      GameObject temp = Instantiate(walls, nextSpawnPoint, Quaternion.identity);
      nextSpawnPoint = temp.transform.GetChild(2).transform.position + new Vector3(0, 50, 0);
    }
    void Start()
    {
        SpawnTile();
    }

}

