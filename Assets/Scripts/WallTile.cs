
using UnityEngine;

public class WallTile : MonoBehaviour
{
    WallSpawner wallspawner;

    // Start is called before the first frame update
    void Start()
    {
        wallspawner = FindObjectOfType<WallSpawner>();
    }

    public void OnTriggerExit(Collider other)
    {
        wallspawner.SpawnTile();
        Destroy(gameObject, 60);
    }
}
