using UnityEngine;

public class Oxygen : MonoBehaviour
{
    public static bool isTriggered = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<AudioManager>().Play("Oxygen");
            Player.oxygenCounter = Player.maxOxygen;
            isTriggered = true;
            Destroy(transform.parent.gameObject);
        }
    }
}
