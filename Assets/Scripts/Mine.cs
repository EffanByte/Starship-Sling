using System;
using UnityEngine;

public class Mine : MonoBehaviour
{
    Player player;
    public float speed = 2.5f;
    private bool movingRight = true;
        
    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<Player>();
        Debug.Log(transform.position);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
                player.Die();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if ((int) (transform.position.x) > 4)
        {
            movingRight = false;
        }
        if ((int) (transform.position.x) < -4)
        {
            movingRight = true;
        }
        
        if (Spawner.moveMines)
        {
            if (movingRight)
            {
                transform.Translate(Vector3.right * speed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.left * speed * Time.deltaTime);
            }
        }
    }
}