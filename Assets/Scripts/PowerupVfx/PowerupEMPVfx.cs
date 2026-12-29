using System.Collections.Generic;
using UnityEngine;

public class PowerupEMPVfx : MonoBehaviour
{
    private const float Life = 0.7f;
    private const float AspectRadiusX = 1.58f;
    private const float AspectRadiusY = 1.45f;

    private class RingWave
    {
        public SpriteRenderer renderer;
        public Color color;
        public float delay;
        public float duration;
        public float startScale;
        public float maxScale;
    }

    private class Tick
    {
        public SpriteRenderer renderer;
        public Vector2 point;
        public Vector2 normal;
        public float delay;
        public float length;
        public float thickness;
    }

    private class Sparkle
    {
        public SpriteRenderer renderer;
        public Vector2 point;
        public float delay;
        public float size;
        public float spin;
        public float phase;
    }

    private Transform space;
    private SpriteRenderer glow;
    private SpriteRenderer coreFlash;
    private SpriteRenderer bolt;
    private readonly List<RingWave> waves = new List<RingWave>();
    private readonly List<Tick> ticks = new List<Tick>();
    private readonly List<Sparkle> sparkles = new List<Sparkle>();
    private float radiusX;
    private float radiusY;
    private float age;
    private bool built;

    private void Start()
    {
        Build();
    }

    private void Build()
    {
        if (built)
        {
            return;
        }
        built = true;

        Vector3 scale = transform.localScale;
        radiusX = AspectRadiusX * Mathf.Abs(scale.x);
        radiusY = AspectRadiusY * Mathf.Abs(scale.y);
        space = PowerupVfx.CreateParentSpaceChild(transform);

        glow = PowerupVfx.CreateChild(space, "Glow", PowerupVfx.Glow(2.6f, 128), PowerupVfx.WithAlpha(PowerupVfx.Blue, 0.3f));
        glow.transform.localPosition = new Vector3(0f, 0f, 0.05f);
        glow.transform.localScale = new Vector3(radiusX * 0.5f, radiusY * 0.5f, 1f);

        coreFlash = PowerupVfx.CreateChild(space, "CoreFlash", PowerupVfx.Glow(1.5f, 128), PowerupVfx.WithAlpha(PowerupVfx.White, 0.95f));
        coreFlash.transform.localPosition = new Vector3(0f, 0f, -0.02f);
        coreFlash.transform.localScale = new Vector3(radiusX * 0.2f, radiusY * 0.2f, 1f);

        bolt = PowerupVfx.CreateChild(space, "Bolt", PowerupVfx.Bolt(256), PowerupVfx.BluePale);
        bolt.transform.localPosition = new Vector3(0f, 0f, -0.03f);
        bolt.transform.localScale = Vector3.zero;

        AddWave(0.024f, PowerupVfx.BluePale, 0f, 0.48f, 0.14f, 1f);
        AddWave(0.018f, PowerupVfx.BlueLight, 0.08f, 0.46f, 0.18f, 0.97f);
        AddWave(0.014f, PowerupVfx.Blue, 0.16f, 0.44f, 0.22f, 0.99f);

        const int tickCount = 8;
        for (int i = 0; i < tickCount; i++)
        {
            float phi = (i / (float)tickCount) * Mathf.PI * 2f + Mathf.PI / 8f;
            Vector2 point = new Vector2(Mathf.Cos(phi) * radiusX, Mathf.Sin(phi) * radiusY);
            Vector2 normal = new Vector2(Mathf.Cos(phi) / radiusX, Mathf.Sin(phi) / radiusY).normalized;

            SpriteRenderer sr = PowerupVfx.CreateChild(space, "Tick" + i, PowerupVfx.Pill(128),
                i % 2 == 0 ? PowerupVfx.BluePale : PowerupVfx.BlueLight);
            sr.enabled = false;

            ticks.Add(new Tick
            {
                renderer = sr,
                point = point,
                normal = normal,
                delay = 0.03f + i * 0.012f,
                length = 0.95f + (i % 2) * 0.3f,
                thickness = 0.09f
            });
        }

        const int sparkleCount = 6;
        for (int i = 0; i < sparkleCount; i++)
        {
            float phi = (i / (float)sparkleCount) * Mathf.PI * 2f + 0.35f;
            Vector2 point = new Vector2(Mathf.Cos(phi) * radiusX * 0.86f, Mathf.Sin(phi) * radiusY * 0.86f);

            SpriteRenderer sr = PowerupVfx.CreateChild(space, "Sparkle" + i, PowerupVfx.Star4(0.5f, 128),
                i % 2 == 0 ? PowerupVfx.BluePale : PowerupVfx.White);
            sr.transform.localPosition = new Vector3(point.x, point.y, -0.01f);
            sr.transform.localScale = Vector3.zero;

            sparkles.Add(new Sparkle
            {
                renderer = sr,
                point = point,
                delay = 0.12f + (i % 3) * 0.055f,
                size = 0.34f + (i % 2) * 0.14f,
                spin = (i % 2 == 0 ? 1f : -1f) * 130f,
                phase = i * 1.7f
            });
        }

        age = 0f;
    }

    private void AddWave(float thickness, Color color, float delay, float duration, float startScale, float maxScale)
    {
        SpriteRenderer sr = PowerupVfx.CreateChild(space, "Wave" + waves.Count, PowerupVfx.Ring(thickness), color);
        sr.transform.localScale = Vector3.zero;
        waves.Add(new RingWave
        {
            renderer = sr,
            color = color,
            delay = delay,
            duration = duration,
            startScale = startScale,
            maxScale = maxScale
        });
    }

    private void Update()
    {
        if (!built)
        {
            return;
        }

        age += Time.deltaTime;
        float lifeT = Mathf.Clamp01(age / Life);

        // Center glow
        float glowK = PowerupVfx.EaseOutCubic(Mathf.Clamp01(age / 0.48f));
        float glowScale = Mathf.Lerp(0.35f, 1.02f, glowK);
        glow.transform.localScale = new Vector3(radiusX * glowScale, radiusY * glowScale, 1f);
        glow.color = PowerupVfx.WithAlpha(PowerupVfx.Blue, 0.3f * (1f - Mathf.Clamp01(age / 0.42f)));

        // Core flash
        float flashK = Mathf.Clamp01(age / 0.15f);
        float flashScale = Mathf.Lerp(0.1f, 0.38f, PowerupVfx.EaseOutCubic(flashK));
        coreFlash.transform.localScale = new Vector3(radiusX * flashScale, radiusY * flashScale, 1f);
        coreFlash.color = PowerupVfx.WithAlpha(PowerupVfx.White, 0.95f * (1f - flashK) * (1f - flashK));

        // Bolt pop
        float boltPopK = Mathf.Clamp01(age / 0.08f);
        float boltFadeK = Mathf.Clamp01((age - 0.12f) / 0.16f);
        float boltScale = 0.88f * PowerupVfx.EaseOutBack(boltPopK, 2.6f) * (1f - boltFadeK * 0.35f);
        bolt.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-12f, 8f, boltPopK));
        bolt.transform.localScale = new Vector3(boltScale, boltScale, 1f);
        bolt.color = PowerupVfx.WithAlpha(PowerupVfx.BluePale, (1f - boltFadeK) * (1f - boltFadeK));

        // Expanding elliptical rings
        for (int i = 0; i < waves.Count; i++)
        {
            RingWave w = waves[i];
            float lt = age - w.delay;
            if (lt <= 0f)
            {
                w.renderer.enabled = false;
                continue;
            }

            w.renderer.enabled = true;
            float k = Mathf.Clamp01(lt / w.duration);
            float s = Mathf.Lerp(w.startScale, w.maxScale, PowerupVfx.EaseOutCubic(k));
            w.renderer.transform.localScale = new Vector3(radiusX * s, radiusY * s, 1f);
            float alpha = w.color.a * Mathf.Min(1f, k * 9f) * Mathf.Pow(1f - k, 1.35f);
            w.renderer.color = PowerupVfx.WithAlpha(w.color, alpha);
        }

        // Radial ticks
        for (int i = 0; i < ticks.Count; i++)
        {
            Tick tick = ticks[i];
            float lt = age - tick.delay;
            if (lt <= 0f)
            {
                tick.renderer.enabled = false;
                continue;
            }

            float k = Mathf.Clamp01(lt / 0.32f);
            if (k >= 1f)
            {
                tick.renderer.enabled = false;
                continue;
            }

            tick.renderer.enabled = true;
            float e = PowerupVfx.EaseOutCubic(k);
            float dist = Mathf.Lerp(0.28f, 1.03f, e);
            tick.renderer.transform.localPosition = new Vector3(tick.point.x * dist, tick.point.y * dist, 0f);
            float angle = Mathf.Atan2(tick.normal.y, tick.normal.x) * Mathf.Rad2Deg - 90f;
            tick.renderer.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            float stretch = Mathf.Lerp(1f, 0.45f, e);
            tick.renderer.transform.localScale = new Vector3(tick.thickness, tick.length * stretch, 1f);
            Color c = tick.renderer.color;
            tick.renderer.color = PowerupVfx.WithAlpha(PowerupVfx.BluePale, (1f - k) * (1f - k));
        }

        // Sparkles
        for (int i = 0; i < sparkles.Count; i++)
        {
            Sparkle sp = sparkles[i];
            float lt = age - sp.delay;
            if (lt <= 0f)
            {
                sp.renderer.enabled = false;
                continue;
            }

            float k = Mathf.Clamp01(lt / 0.36f);
            if (k >= 1f)
            {
                sp.renderer.enabled = false;
                continue;
            }

            sp.renderer.enabled = true;
            float pop = PowerupVfx.EaseOutBack(Mathf.Clamp01(lt / 0.11f), 2.8f);
            float shrink = 1f - PowerupVfx.EaseOutCubic(k);
            sp.renderer.transform.localScale = Vector3.one * (sp.size * pop * shrink);
            sp.renderer.transform.localRotation = Quaternion.Euler(0f, 0f, sp.phase * 30f + sp.spin * lt);
            sp.renderer.color = PowerupVfx.WithAlpha(sp.renderer.sprite != null && i % 2 == 0 ? PowerupVfx.BluePale : PowerupVfx.White, shrink);
        }

        if (lifeT >= 1f)
        {
            enabled = false;
        }
    }
}
