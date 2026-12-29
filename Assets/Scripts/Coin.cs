using UnityEngine;
using TMPro;

public class Coin : MonoBehaviour
{
    public float turnSpeed = 90f;   
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,turnSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name != "player")
            return;
        FindObjectOfType<AudioManager>().Play("Gem");
        Destroy(gameObject);
        Player.coins++;
    }
}