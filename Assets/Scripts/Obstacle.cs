using UnityEngine;

public class Obstacle : MonoBehaviour
{
    Player player;
    public float moveSpeed = 2.0f;
    public Mesh[] meshes;

    void Start()
    {
        player = FindObjectOfType<Player>();

        MeshFilter meshFilter = GetComponent<MeshFilter>();
        meshFilter.mesh = meshes[Random.Range(0, meshes.Length)];

        ScaleMeshToFitCollider();
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (GetComponent<BoxCollider>())
        {
            if (collider.CompareTag("Player"))
            {
                if (Player.extraLife)
                {
                    // Handle extra life logic
                }
                player.Die();
            }
        }
    }

    void Update()
    {
        if (Spawner.moveObstacles)
        {
            MoveDownward();
        }
    }

    private void MoveDownward()
    {
        transform.Translate(Vector3.down * (moveSpeed * Time.deltaTime));
    }

    private void ScaleMeshToFitCollider()
    {
        BoxCollider boxCollider = GetComponent<BoxCollider>();
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (boxCollider != null && meshFilter != null)
        {
            Vector3 meshSize = meshFilter.mesh.bounds.size;
            Vector3 colliderSize = boxCollider.size;
            

            // Scale the mesh to fit inside the collider
            Vector3 newScale = transform.localScale;
            newScale.x *= colliderSize.x / meshSize.x;
                
            newScale.y *= colliderSize.y / meshSize.z;
            newScale.z *= colliderSize.z / meshSize.z;

            transform.localScale = newScale;
        }
    }
}