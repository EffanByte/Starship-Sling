using UnityEngine;

public class Powerups : MonoBehaviour
{
    public float blasterRangeY = 10f;
    public float blasterRangeX = 0.5f;
    public GameObject AuraPrefab;
    public GameObject aurainstance;
    public GameObject EMPPrefab;
    public GameObject explosionPrefab;
    public GameObject gunShotPrefab;
    public GameObject player;
    public static PowerupAuraVfx auraVfx;

    public void ExtraLife()
    {
        if (Player.coins >= 30 && !Player.extraLife)
        {
            FindObjectOfType<AudioManager>().Play("Shield");
            // Deduct the required coins
            Player.coins -= 30;

            // Set extra life to true
            Player.extraLife = true;

            // Instantiate the aura and start its intro
            aurainstance = Instantiate(AuraPrefab, player.transform.position + new Vector3(0, 0, 0), Quaternion.identity);
            aurainstance.transform.SetParent(player.transform); // Make the aura a child of the player

            auraVfx = aurainstance.GetComponent<PowerupAuraVfx>();
            if (auraVfx != null)
            {
                auraVfx.PlayIntro();
            }
        }
        else
        {
            FindObjectOfType<AudioManager>().Play("Broke");
        }
    }
    
    public void Blaster()
    {
        Slingshot.blaster = true;
        if (Player.coins >= 15)
        {
            FindObjectOfType<AudioManager>().Play("Blaster");
            Player.coins -= 15;
            GameObject gunshot = Instantiate(gunShotPrefab, player.transform.position, Quaternion.Euler(0, 0, -90));
            gunshot.transform.SetParent(player.transform);
            Destroy(gunshot, 0.5f);
            DestroyObstacleInFront();
        }
        else
        {
            FindObjectOfType<AudioManager>().Play("Broke");
        }
    }

    void DestroyObstacleInFront()
    {
        Vector3 playerVelocity = player.GetComponent<Rigidbody>().linearVelocity;
        Vector3 playerDirection = playerVelocity.normalized;

        // If player is stationary, default to forward direction
        if (playerDirection == Vector3.zero)
        {
            playerDirection = Vector3.up; // Assuming "up" is forward
        }

        Vector3 playerPosition = transform.position;
        Vector3 boxCenter = playerPosition + playerDirection * (blasterRangeY / 2);
        Vector3 boxHalfExtents = new Vector3(blasterRangeX / 2, blasterRangeY / 2, 1f);

        Collider[] hitColliders = Physics.OverlapBox(boxCenter, boxHalfExtents, transform.parent.transform.rotation);
        foreach (var hitCollider in hitColliders)
        {
            Debug.Log(hitCollider);
            if (hitCollider.CompareTag("Obstacle"))
            {
                GameObject explosion = Instantiate(explosionPrefab, hitCollider.transform.position, Quaternion.identity);
                Destroy(hitCollider.gameObject);
                Destroy(explosion, 1f);
                return;
            }
        }
        
    }

    
    public void EMP()
    {
        if (Player.coins >= 25)
        {
            FindObjectOfType<AudioManager>().Play("EMP");
            Player.coins -= 25;
            DestroyMineAroundPlayer();
        }
        else
        {
            FindObjectOfType<AudioManager>().Play("Broke");
        }
    }
   
    public void DestroyMineAroundPlayer()
    {
        float radius = 10f; // Define the radius within which to detect mines
        Vector3 playerPosition = transform.position + new Vector3(0, 5, -2);

        // Instantiate the EMP sprite at the player's position
        GameObject empInstance = Instantiate(EMPPrefab, playerPosition, Quaternion.identity);

        // Optionally, destroy the EMP sprite after the animation has played
        // Assuming the animation is 1 second long, adjust the duration as needed
        Destroy(empInstance, 0.7f);

        Collider[] hitColliders = Physics.OverlapSphere(playerPosition, radius);

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Mine"))
            {
                GameObject explosion = Instantiate(explosionPrefab, hitCollider.transform.position, Quaternion.identity);
                Destroy(hitCollider.gameObject);
                Destroy(explosion, 1f);
                return;
            }
        }
    }
}
