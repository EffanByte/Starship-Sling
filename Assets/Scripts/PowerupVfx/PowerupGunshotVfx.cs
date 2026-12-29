using System.Collections.Generic;
using UnityEngine;

public class PowerupGunshotVfx : MonoBehaviour
{
    private const float Life = 0.5f;
    private const float ShotDelay = 0.1f;
    private const float TravelTime = 0.4f;
    private const float TravelDistance = 11f;

    private class MuzzleDot
    {
        public SpriteRenderer renderer;
        public Vector2 direction;
        public float delay;
        public float distance;
        public float size;
        public Color color;
    }

    private class TrailDot
    {
        public SpriteRenderer renderer;
        public float offset;
        public float size;
        public float phase;
        public Color color;
    }

    private Transform space;
    private Transform shot;
    private SpriteRenderer shotGlow;
    private SpriteRenderer shotCore;
    private readonly List<TrailDot> trailDots = new List<TrailDot>();

    private SpriteRenderer muzzleGlow;
    private SpriteRenderer muzzleStar;
    private SpriteRenderer muzzleRing;
    private readonly List<MuzzleDot> muzzleDots = new List<MuzzleDot>();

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

        space = PowerupVfx.CreateParentSpaceChild(transform);

        // Muzzle flash
        muzzleGlow = PowerupVfx.CreateChild(space, "MuzzleGlow", PowerupVfx.Glow(2f, 128), PowerupVfx.WithAlpha(PowerupVfx.Amber, 0.7f));
        muzzleGlow.transform.localPosition = new Vector3(0f, 0f, 0.04f);
        muzzleGlow.transform.localScale = Vector3.zero;

        muzzleRing = PowerupVfx.CreateChild(space, "MuzzleRing", PowerupVfx.Ring(0.07f), PowerupVfx.AmberPale);
        muzzleRing.transform.localPosition = new Vector3(0f, 0f, 0.01f);
        muzzleRing.transform.localScale = Vector3.zero;

        muzzleStar = PowerupVfx.CreateChild(space, "MuzzleStar", PowerupVfx.Star4(0.46f, 256), PowerupVfx.White);
        muzzleStar.transform.localPosition = new Vector3(0f, 0f, -0.01f);
        muzzleStar.transform.localScale = Vector3.zero;

        const int muzzleDotCount = 7;
        for (int i = 0; i < muzzleDotCount; i++)
        {
            float angle = i * (Mathf.PI * 2f / muzzleDotCount) + 0.35f;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) - 0.35f).normalized;
            SpriteRenderer sr = PowerupVfx.CreateChild(space, "MuzzleDot" + i, PowerupVfx.Disc(64),
                i % 2 == 0 ? PowerupVfx.AmberLight : PowerupVfx.AmberPale);
            sr.transform.localScale = Vector3.zero;
            muzzleDots.Add(new MuzzleDot
            {
                renderer = sr,
                direction = dir,
                delay = i * 0.006f,
                distance = 0.72f + (i % 3) * 0.16f,
                size = 0.11f + (i % 2) * 0.04f,
                color = i % 2 == 0 ? PowerupVfx.AmberLight : PowerupVfx.AmberPale
            });
        }

        // Projectile
        GameObject shotGo = new GameObject("Shot");
        shot = shotGo.transform;
        shot.SetParent(space, false);
        shot.localPosition = new Vector3(0f, 0.35f, 0f);

        shotGlow = PowerupVfx.CreateChild(shot, "ShotGlow", PowerupVfx.Glow(2f, 128), PowerupVfx.WithAlpha(PowerupVfx.Amber, 0.75f));
        shotGlow.transform.localPosition = new Vector3(0f, 0f, 0.05f);
        shotGlow.transform.localScale = Vector3.zero;

        shotCore = PowerupVfx.CreateChild(shot, "ShotCore", PowerupVfx.Pill(128), PowerupVfx.White);
        shotCore.transform.localScale = Vector3.zero;

        for (int i = 0; i < 5; i++)
        {
            SpriteRenderer sr = PowerupVfx.CreateChild(shot, "Trail" + i, PowerupVfx.Disc(64), PowerupVfx.AmberLight);
            sr.transform.localPosition = new Vector3(0f, -0.45f, 0f);
            sr.transform.localScale = Vector3.zero;
            Color c = Color.Lerp(PowerupVfx.AmberPale, PowerupVfx.AmberDeep, i / 4f);
            trailDots.Add(new TrailDot
            {
                renderer = sr,
                offset = 0.42f + i * 0.34f + i * i * 0.03f,
                size = 0.17f - i * 0.028f,
                phase = i * 1.4f,
                color = c
            });
        }

        age = 0f;
    }

    private void Update()
    {
        if (!built)
        {
            return;
        }

        age += Time.deltaTime;
        float lifeFade = Mathf.Clamp01((Life - age) / 0.07f);

        UpdateMuzzle(lifeFade);
        UpdateShot(lifeFade);

        if (age >= Life)
        {
            enabled = false;
        }
    }

    private void UpdateMuzzle(float lifeFade)
    {
        float k = Mathf.Clamp01(age / 0.22f);
        float fade = 1f - k;
        bool visible = k < 1f;

        muzzleGlow.enabled = visible;
        muzzleRing.enabled = visible;
        muzzleStar.enabled = visible;

        if (visible)
        {
            float pop = PowerupVfx.EaseOutBack(Mathf.Clamp01(age / 0.07f), 2.6f);
            float glowScale = Mathf.Lerp(0.35f, 1.15f, PowerupVfx.EaseOutCubic(k));
            muzzleGlow.transform.localScale = new Vector3(glowScale, glowScale * 1.15f, 1f);
            muzzleGlow.color = PowerupVfx.WithAlpha(PowerupVfx.Amber, 0.7f * fade * fade);

            float ringScale = Mathf.Lerp(0.22f, 1.1f, PowerupVfx.EaseOutCubic(k));
            muzzleRing.transform.localScale = Vector3.one * ringScale;
            muzzleRing.color = PowerupVfx.WithAlpha(PowerupVfx.AmberPale, fade * fade);

            float starScale = 1.05f * pop * Mathf.Lerp(1f, 0.45f, k);
            muzzleStar.transform.localScale = Vector3.one * starScale;
            muzzleStar.transform.localRotation = Quaternion.Euler(0f, 0f, 40f * k);
            Color starColor = Color.Lerp(PowerupVfx.White, PowerupVfx.AmberPale, k);
            muzzleStar.color = PowerupVfx.WithAlpha(starColor, Mathf.Clamp01((1f - k) * 1.8f));
        }

        for (int i = 0; i < muzzleDots.Count; i++)
        {
            MuzzleDot dot = muzzleDots[i];
            float lt = age - dot.delay;
            if (lt <= 0f)
            {
                dot.renderer.enabled = false;
                continue;
            }

            float dk = Mathf.Clamp01(lt / 0.26f);
            if (dk >= 1f)
            {
                dot.renderer.enabled = false;
                continue;
            }

            dot.renderer.enabled = true;
            float e = PowerupVfx.EaseOutCubic(dk);
            Vector2 pos = dot.direction * (0.12f + dot.distance * e);
            dot.renderer.transform.localPosition = new Vector3(pos.x, pos.y, 0f);
            dot.renderer.transform.localScale = Vector3.one * (dot.size * Mathf.Lerp(1f, 0.25f, e));
            dot.renderer.color = PowerupVfx.WithAlpha(dot.color, (1f - dk) * (1f - dk));
        }
    }

    private void UpdateShot(float lifeFade)
    {
        float lt = age - ShotDelay;
        if (lt <= 0f)
        {
            shot.gameObject.SetActive(false);
            return;
        }

        shot.gameObject.SetActive(true);
        float k = Mathf.Clamp01(lt / TravelTime);
        float y = 0.35f + TravelDistance * k;
        shot.localPosition = new Vector3(0f, y, 0f);

        float pop = PowerupVfx.EaseOutBack(Mathf.Clamp01(lt / 0.07f), 2.2f);
        float shrink = Mathf.Lerp(1f, 0.72f, k);

        shotGlow.transform.localScale = new Vector3(0.62f * pop, 0.86f * pop, 1f);
        shotGlow.color = PowerupVfx.WithAlpha(PowerupVfx.Amber, 0.75f * lifeFade);

        shotCore.transform.localScale = new Vector3(0.3f * pop * shrink, 0.52f * pop, 1f);
        shotCore.color = PowerupVfx.WithAlpha(Color.Lerp(PowerupVfx.White, PowerupVfx.AmberPale, k * 0.5f), lifeFade);

        for (int i = 0; i < trailDots.Count; i++)
        {
            TrailDot dot = trailDots[i];
            float wobble = Mathf.Sin(age * 46f + dot.phase) * 0.05f * (0.4f + k);
            dot.renderer.transform.localPosition = new Vector3(wobble, -dot.offset, 0f);
            float s = dot.size * pop * Mathf.Lerp(1f, 0.45f, k);
            dot.renderer.transform.localScale = new Vector3(s, s, 1f);
            float alpha = lifeFade * Mathf.Lerp(0.95f, 0.35f, i / 4f);
            dot.renderer.color = PowerupVfx.WithAlpha(dot.color, alpha);
        }
    }
}
