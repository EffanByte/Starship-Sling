using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OxygenBarUI : MonoBehaviour
{
    public Image[] segments;
    public TextMeshProUGUI oxygenValueText;

    public Color healthyColor = new Color(0.18f, 0.89f, 1.0f, 1f);
    public Color warningColor = new Color(1.0f, 0.90f, 0.23f, 1f);
    public Color dangerColor = new Color(1.0f, 0.24f, 0.40f, 1f);

    public Color healthyTextColor = new Color(0.92f, 0.99f, 1.0f, 1f);
    public Color warningTextColor = new Color(1.0f, 0.95f, 0.62f, 1f);
    public Color dangerTextColor = new Color(1.0f, 0.72f, 0.78f, 1f);

    public int warningThreshold = 6;
    public int dangerThreshold = 3;
    public float lowPulseSpeed = 5f;

    private bool inDanger = false;
    private Color activeFillColor = Color.white;
    private Color activeTextColor = Color.white;

    private void Start()
    {
        UpdateOxygenBars();
    }

    private void OnEnable()
    {
        UpdateOxygenBars();
    }

    public void UpdateOxygenBars()
    {
        int max = Mathf.Max(1, Player.maxOxygen);
        int current = Mathf.Clamp(Player.oxygenCounter, 0, max);
        int count = segments != null ? segments.Length : 0;
        int filled = count > 0 ? Mathf.RoundToInt((float)current / max * count) : 0;

        Color fillColor;
        Color textColor;

        if (current >= warningThreshold)
        {
            fillColor = healthyColor;
            textColor = healthyTextColor;
            inDanger = false;
        }
        else if (current >= dangerThreshold)
        {
            fillColor = warningColor;
            textColor = warningTextColor;
            inDanger = false;
        }
        else
        {
            fillColor = dangerColor;
            textColor = dangerTextColor;
            inDanger = true;
        }

        activeFillColor = fillColor;
        activeTextColor = textColor;

        if (segments != null)
        {
            for (int i = 0; i < segments.Length; i++)
            {
                Image segment = segments[i];
                if (segment == null) continue;
                bool on = i < filled;
                if (segment.enabled != on) segment.enabled = on;
            }
        }

        if (oxygenValueText != null)
        {
            oxygenValueText.text = current + "/" + max;
        }

        ApplyColors(Time.unscaledTime);
    }

    private void Update()
    {
        if (!inDanger) return;
        ApplyColors(Time.unscaledTime);
    }

    private void ApplyColors(float time)
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(time * lowPulseSpeed);

        Color segColor = activeFillColor;
        if (inDanger)
        {
            segColor.a = Mathf.Lerp(0.62f, 1f, pulse);
        }

        if (segments != null)
        {
            for (int i = 0; i < segments.Length; i++)
            {
                Image segment = segments[i];
                if (segment != null && segment.enabled)
                {
                    segment.color = segColor;
                }
            }
        }

        if (oxygenValueText != null)
        {
            Color textColor = activeTextColor;
            if (inDanger)
            {
                textColor = Color.Lerp(activeTextColor, Color.white, pulse * 0.35f);
            }
            oxygenValueText.color = textColor;
        }
    }
}
