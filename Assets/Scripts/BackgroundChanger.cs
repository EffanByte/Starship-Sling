using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BackgroundChanger : MonoBehaviour
{
    public Image currentBackgroundImage;
    public Image nextBackgroundImage;
    public Sprite[] backgroundSprites;
    public float fadeDuration = 1f;

    public static int currentSpriteIndex = 0;

    private Coroutine fadeRoutine;

    void Start()
    {
        currentSpriteIndex = 0;

        if (nextBackgroundImage != null)
        {
            nextBackgroundImage.sprite = null;
            nextBackgroundImage.color = new Color(1f, 1f, 1f, 0f);
            nextBackgroundImage.enabled = false;
        }

        if (currentBackgroundImage != null && backgroundSprites != null && backgroundSprites.Length > 0)
        {
            currentBackgroundImage.sprite = backgroundSprites[0];
            currentBackgroundImage.color = Color.white;
        }

        ChangeLightColor(GetLightColorForStage(1));
    }

    public void UpdateBackgroundForStage(int stage)
    {
        int spriteIndex;
        Color lightColor;

        switch (stage)
        {
            case 1:
                spriteIndex = 0;
                lightColor = new Color(113 / 255f, 204 / 255f, 222 / 255f);
                break;
            case 2:
                spriteIndex = 1;
                lightColor = new Color(102 / 255f, 222 / 255f, 138 / 255f);
                break;
            case 3:
                spriteIndex = 2;
                lightColor = new Color(156 / 255f, 103 / 255f, 235 / 255f);
                break;
            case 4:
                spriteIndex = 3;
                lightColor = new Color(1f, 0f, 0f, 1f);
                break;
            case 5:
                spriteIndex = 4;
                lightColor = new Color(212 / 255f, 57 / 255f, 67 / 255f);
                break;
            case 6:
                spriteIndex = 5;
                lightColor = new Color(69 / 255f, 31 / 255f, 153 / 255f);
                break;
            default:
                spriteIndex = 1;
                lightColor = new Color(0.3647f, 0.7843f, 0.2627f);
                break;
        }

        if (backgroundSprites != null && backgroundSprites.Length > 0)
        {
            spriteIndex = Mathf.Clamp(spriteIndex, 0, backgroundSprites.Length - 1);
        }
        else
        {
            spriteIndex = 0;
        }

        currentSpriteIndex = spriteIndex;
        ChangeLightColor(lightColor);

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }
        fadeRoutine = StartCoroutine(FadeToNewSprite(spriteIndex));
    }

    private Color GetLightColorForStage(int stage)
    {
        switch (stage)
        {
            case 2: return new Color(102 / 255f, 222 / 255f, 138 / 255f);
            case 3: return new Color(156 / 255f, 103 / 255f, 235 / 255f);
            case 4: return new Color(1f, 0f, 0f, 1f);
            case 5: return new Color(212 / 255f, 57 / 255f, 67 / 255f);
            case 6: return new Color(69 / 255f, 31 / 255f, 153 / 255f);
            default: return new Color(113 / 255f, 204 / 255f, 222 / 255f);
        }
    }

    private IEnumerator FadeToNewSprite(int newSpriteIndex)
    {
        if (currentBackgroundImage == null || nextBackgroundImage == null || backgroundSprites == null || backgroundSprites.Length == 0)
        {
            yield break;
        }

        newSpriteIndex = Mathf.Clamp(newSpriteIndex, 0, backgroundSprites.Length - 1);
        Sprite targetSprite = backgroundSprites[newSpriteIndex];

        nextBackgroundImage.sprite = targetSprite;
        nextBackgroundImage.color = new Color(1f, 1f, 1f, 0f);
        nextBackgroundImage.enabled = true;

        float duration = Mathf.Max(0.01f, fadeDuration);
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(timer / duration));
            nextBackgroundImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        nextBackgroundImage.color = Color.white;
        currentBackgroundImage.sprite = targetSprite;
        currentBackgroundImage.color = Color.white;
        nextBackgroundImage.enabled = false;
        nextBackgroundImage.sprite = null;
        nextBackgroundImage.color = new Color(1f, 1f, 1f, 0f);
        fadeRoutine = null;
    }

    private void ChangeLightColor(Color newColor)
    {
        GameObject lightObject = GameObject.FindGameObjectWithTag("Light");
        if (lightObject != null)
        {
            Light directionalLight = lightObject.GetComponent<Light>();
            if (directionalLight != null)
            {
                directionalLight.color = newColor;
            }
        }
    }
}
