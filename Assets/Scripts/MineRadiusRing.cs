using UnityEngine;

public class MineRadiusRing : MonoBehaviour
{
    public CapsuleCollider sourceCollider;
    public SpriteRenderer glowRenderer;

    [Tooltip("Main ring radius as a fraction of the sprite width (matches the generated ring texture).")]
    public float ringRadiusFraction = 0.455f;
    public float fallbackRadius = 2.5f;

    public float pulseSpeed = 2.2f;
    public float pulseScale = 0.012f;
    public float spinSpeed = 14f;
    public float minAlpha = 0.72f;
    public float maxAlpha = 1f;

    private SpriteRenderer ringRenderer;
    private float baseScale = 1f;
    private float glowBaseScale = 2.4f;
    private Color ringBaseColor = Color.white;
    private Color glowBaseColor = Color.white;
    private float phase;

    private void Awake()
    {
        ringRenderer = GetComponent<SpriteRenderer>();
        if (sourceCollider == null)
        {
            sourceCollider = GetComponentInParent<CapsuleCollider>();
        }

        if (ringRenderer != null)
        {
            ringBaseColor = ringRenderer.color;
        }
        if (glowRenderer != null)
        {
            glowBaseColor = glowRenderer.color;
            glowBaseScale = glowRenderer.transform.localScale.x;
        }
        phase = Random.value * Mathf.PI * 2f;
    }

    private void Start()
    {
        if (ringRenderer == null || ringRenderer.sprite == null) return;

        float radius = fallbackRadius;
        if (sourceCollider != null)
        {
            Vector3 lossyScale = sourceCollider.transform.lossyScale;
            float maxScale = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z));
            radius = sourceCollider.radius * maxScale;
        }

        float spriteWidth = ringRenderer.sprite.bounds.size.x;
        float desiredRingDiameter = radius * 2f;
        float textureRingDiameter = spriteWidth * ringRadiusFraction * 2f;
        baseScale = desiredRingDiameter / Mathf.Max(0.0001f, textureRingDiameter);

        ringRenderer.transform.localScale = new Vector3(baseScale, baseScale, 1f);
    }

    private void Update()
    {
        float t = Time.time * pulseSpeed + phase;
        float pulse = Mathf.Sin(t);

        if (ringRenderer != null)
        {
            float s = baseScale * (1f + pulseScale * pulse);
            ringRenderer.transform.localScale = new Vector3(s, s, 1f);

            if (spinSpeed != 0f)
            {
                transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);
            }

            Color c = ringBaseColor;
            c.a = ringBaseColor.a * Mathf.Lerp(minAlpha, maxAlpha, 0.5f + 0.5f * pulse);
            ringRenderer.color = c;
        }

        if (glowRenderer != null)
        {
            float gp = 0.5f + 0.5f * Mathf.Sin(t * 0.8f + 0.7f);
            Color gc = glowBaseColor;
            gc.a = glowBaseColor.a * Mathf.Lerp(0.72f, 1f, gp);
            glowRenderer.color = gc;

            float gs = glowBaseScale * (1f + 0.06f * gp);
            glowRenderer.transform.localScale = new Vector3(gs, gs, 1f);
        }
    }
}
