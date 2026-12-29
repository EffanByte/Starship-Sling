using System.Collections.Generic;
using UnityEngine;

public class PowerupExplosionVfx : MonoBehaviour
{
    private const float Life = 0.9f;
    private const float RadiusPerScale = 0.895f;
    private const int ShardCount = 16;

    private class Ring
    {
        public SpriteRenderer renderer;
        public Color color;
        public float delay;
        public float duration;
        public float startRadius;
        public float endRadius;
    }

    private class Shard
    {
        public SpriteRenderer renderer;
        public Vector2 direction;
        public float delay;
        public float distance;
        public float spin;
        public float size;
        public float taper;
        public Color color;
    }

    private Transform space;
    private SpriteRenderer glow;
    private SpriteRenderer burstStar;
    private SpriteRenderer coreFlash;
    private readonly List<Ring> rings = new List<Ring>();
    private readonly List<Shard> shards = new List<Shard>();
    private float radius;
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

        radius = RadiusPerScale * Mathf.Abs(transform.localScale.x);
        space = PowerupVfx.CreateParentSpaceChild(transform);

        glow = PowerupVfx.CreateChild(space, "Glow", PowerupVfx.Glow(2.2f, 128), PowerupVfx.WithAlpha(PowerupVfx.Amber, 0.38f));
        glow.transform.localPosition = new Vector3(0f, 0f, 0.05f);
        glow.transform.localScale = Vector3.one * (radius * 0.7f);

        burstStar = PowerupVfx.CreateChild(space, "BurstStar", PowerupVfx.Burst(8, 0.36f, 256), PowerupVfx.White);
        burstStar.transform.localPosition = new Vector3(0f, 0f, 0.02f);
        burstStar.transform.localScale = Vector3.zero;

        coreFlash = PowerupVfx.CreateChild(space, "CoreFlash", PowerupVfx.Glow(1.4f, 128), PowerupVfx.White);
        coreFlash.transform.localPosition = new Vector3(0f, 0f, -0.01f);
        coreFlash.transform.localScale = Vector3.zero;

        AddRing(0.055f, PowerupVfx.AmberPale, 0f, 0.42f, 0.22f, 1f);
        AddRing(0.032f, PowerupVfx.AmberLight, 0.07f, 0.4f, 0.26f, 0.96f);
        AddRing(0.022f, PowerupVfx.Amber, 0.14f, 0.38f, 0.3f, 0.9f);

        for (int i = 0; i < ShardCount; i++)
        {
            Sprite shape;
            float size;
            float taper;
            Color color;
            switch (i % 5)
            {
                case 0:
                    shape = PowerupVfx.Diamond(128);
                    size = 0.19f;
                    taper = 0.7f;
                    color = PowerupVfx.AmberLight;
                    break;
                case 1:
                    shape = PowerupVfx.Square(64);
                    size = 0.13f;
                    taper = 0.75f;
                    color = PowerupVfx.AmberPale;
                    break;
                case 2:
                    shape = PowerupVfx.Triangle(64);
                    size = 0.17f;
                    taper = 0.7f;
                    color = PowerupVfx.AmberDeep;
                    break;
                case 3:
                    shape = PowerupVfx.Star4(0.5f, 128);
                    size = 0.22f;
                    taper = 0.55f;
                    color = PowerupVfx.White;
                    break;
                default:
                    shape = PowerupVfx.Disc(64);
                    size = 0.09f;
                    taper = 0.6f;
                    color = PowerupVfx.Amber;
                    break;
            }

            SpriteRenderer sr = PowerupVfx.CreateChild(space, "Shard" + i, shape, color);
            sr.enabled = false;

            float angle = (i / (float)ShardCount) * Mathf.PI * 2f + (i % 2 == 0 ? 0.18f : -0.14f);
            shards.Add(new Shard
            {
                renderer = sr,
                direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)),
                delay = (i % 4) * 0.012f,
                distance = radius * (0.72f + (i % 3) * 0.13f),
                spin = (i % 2 == 0 ? 1f : -1f) * (210f + i * 16f),
                size = size,
                taper = taper,
                color = color
            });
        }

        age = 0f;
    }

    private void AddRing(float thickness, Color color, float delay, float duration, float startRadius, float endRadius)
    {
        SpriteRenderer sr = PowerupVfx.CreateChild(space, "Ring" + rings.Count, PowerupVfx.Ring(thickness), color);
        sr.transform.localScale = Vector3.zero;
        rings.Add(new Ring
        {
            renderer = sr,
            color = color,
            delay = delay,
            duration = duration,
            startRadius = startRadius,
            endRadius = endRadius
        });
    }

    private void Update()
    {
        if (!built)
        {
            return;
        }

        age += Time.deltaTime;

        // Soft glow
        float glowK = PowerupVfx.EaseOutCubic(Mathf.Clamp01(age / 0.3f));
        glow.transform.localScale = Vector3.one * Mathf.Lerp(radius * 0.7f, radius * 1.35f, glowK);
        glow.color = PowerupVfx.WithAlpha(PowerupVfx.Amber, 0.38f * (1f - Mathf.Clamp01(age / 0.3f)));

        // Star burst pop
        float starK = Mathf.Clamp01(age / 0.34f);
        float starPop = Mathf.Clamp01(age / 0.16f);
        float starScale = radius * 0.82f * PowerupVfx.EaseOutBack(starPop, 2.2f);
        burstStar.transform.localScale = Vector3.one * starScale;
        burstStar.transform.localRotation = Quaternion.Euler(0f, 0f, 28f * PowerupVfx.EaseOutCubic(starK));
        Color starColor = Color.Lerp(PowerupVfx.White, PowerupVfx.AmberLight, Mathf.Clamp01(age / 0.1f));
        burstStar.color = PowerupVfx.WithAlpha(starColor, Mathf.Pow(1f - starK, 1.8f));

        // Bright core
        float coreK = Mathf.Clamp01(age / 0.16f);
        coreFlash.transform.localScale = Vector3.one * (radius * 0.42f * PowerupVfx.EaseOutCubic(coreK));
        coreFlash.color = PowerupVfx.WithAlpha(PowerupVfx.White, (1f - coreK) * (1f - coreK));

        // Rings
        for (int i = 0; i < rings.Count; i++)
        {
            Ring ring = rings[i];
            float lt = age - ring.delay;
            if (lt <= 0f)
            {
                ring.renderer.enabled = false;
                continue;
            }

            float k = Mathf.Clamp01(lt / ring.duration);
            if (k >= 1f)
            {
                ring.renderer.enabled = false;
                continue;
            }

            ring.renderer.enabled = true;
            float r = Mathf.Lerp(ring.startRadius, ring.endRadius, PowerupVfx.EaseOutCubic(k)) * radius;
            ring.renderer.transform.localScale = Vector3.one * r;
            float alpha = ring.color.a * Mathf.Min(1f, k * 10f) * Mathf.Pow(1f - k, 1.4f);
            ring.renderer.color = PowerupVfx.WithAlpha(ring.color, alpha);
        }

        // Confetti shards
        for (int i = 0; i < shards.Count; i++)
        {
            Shard shard = shards[i];
            float lt = age - shard.delay;
            if (lt <= 0f)
            {
                shard.renderer.enabled = false;
                continue;
            }

            float k = Mathf.Clamp01(lt / 0.55f);
            if (k >= 1f)
            {
                shard.renderer.enabled = false;
                continue;
            }

            shard.renderer.enabled = true;
            float e = PowerupVfx.EaseOutCubic(k);
            float dist = radius * 0.18f + shard.distance * e;
            Vector2 pos = shard.direction * dist;
            shard.renderer.transform.localPosition = new Vector3(pos.x, pos.y, 0f);
            shard.renderer.transform.localRotation = Quaternion.Euler(0f, 0f, shard.spin * e);
            float scale = shard.size * PowerupVfx.EaseOutBack(Mathf.Clamp01(lt / 0.1f), 2f) * Mathf.Lerp(1f, shard.taper, e);
            shard.renderer.transform.localScale = Vector3.one * scale;
            shard.renderer.color = PowerupVfx.WithAlpha(shard.color, Mathf.Clamp01((1f - k) * 2.2f));
        }

        if (age >= Life)
        {
            enabled = false;
        }
    }
}
