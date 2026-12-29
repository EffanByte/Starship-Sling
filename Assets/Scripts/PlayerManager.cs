using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;


public class Player : MonoBehaviour
{
    bool alive = true;
    public static bool extraLife;
    public static int coins = 100;
    public static int score = 1;
    public TextMeshProUGUI ScoreCounterTMP;
    public TextMeshProUGUI CoinCounterTMP;
    public Rigidbody rb;
    public static int oxygenCounter = 10;
    public static int maxOxygen = 10;
    public int startingCoins = 100;
    
    public Image extraLifeIcon;
    public Sprite originalLifeSprite;
    public Sprite glowLifeSprite;
    public Image blasterIcon;
    public Sprite originalBlasterSprite;
    public Sprite glowBlasterSprite;
    public Image empIcon;
    public Sprite originalEMPSprite;
    public Sprite glowEMPSprite;

    public OxygenBarUI oxygenBarUI;
    public Slingshot slingshot;

    public int blasterCost = 15;
    public int extraLifeCost = 30;
    public int empCost = 25;
    public Powerups powerups;
    public BackgroundChanger backgroundChanger;
    public PausePlay menu;

    public void Start()
    {
        originalLifeSprite = extraLifeIcon.sprite;
        originalBlasterSprite = blasterIcon.sprite;
        originalEMPSprite = empIcon.sprite;

        FindObjectOfType<AudioManager>().Play("BGM");
    }
    private void FixedUpdate()
    {
        if (!alive) return;
    }

    private void Update()
    {
        UpdateScore();
        UpdateCoins();
        if (slingshot.isShot())
        {
            DecreaseOxygen();
        }

        if (Oxygen.isTriggered)
        {
            oxygenBarUI.UpdateOxygenBars();
            Oxygen.isTriggered = false;
        }

        UpdatePowerUpIcons();
    }

    public void Die()
    {
        if (extraLife)
        {
            FindObjectOfType<AudioManager>().Play("ShieldPop");
            extraLife = false;
            if (Powerups.auraVfx != null)
            {
                Powerups.auraVfx.PlayEnd();
            }
            Destroy(powerups.aurainstance,0.5f);
        }
        else
        {
            oxygenCounter = maxOxygen;
            oxygenBarUI.UpdateOxygenBars();
            alive = false;
            extraLife = false;
            coins = startingCoins;
            menu.GameOver(score);
            backgroundChanger.UpdateBackgroundForStage(1);
        }
    }

    public void UpdateScore()
    {
        score = (int)(rb.transform.position.y + 5);
        ScoreCounterTMP.text = score.ToString();
    }

    public void UpdateCoins()
    {
        CoinCounterTMP.text = coins.ToString();
    }

    public void DecreaseOxygen()
    {
        oxygenCounter--;
        oxygenBarUI.UpdateOxygenBars();
        slingshot.shotFalse();
    }

    private void UpdatePowerUpIcons()
    {
        // Change to glow sprites if the player has enough coins, otherwise revert to the original sprite
        if (coins >= extraLifeCost)
        {
            extraLifeIcon.sprite = glowLifeSprite;
        }
        else
        {
            extraLifeIcon.sprite = originalLifeSprite;
        }

        if (coins >= blasterCost)
        {
            blasterIcon.sprite = glowBlasterSprite;
        }
        else
        {
            blasterIcon.sprite = originalBlasterSprite; // Revert to the original sprite
        }

        if (coins >= empCost)
        {
            empIcon.sprite = glowEMPSprite;
        }
        else
        {
            empIcon.sprite = originalEMPSprite; // Revert to the original sprite
        }
    }
}
