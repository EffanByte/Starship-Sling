using System.Collections.Generic;
using UnityEngine;

public class PowerupAuraVfx : MonoBehaviour
{
    private enum AuraState { Intro, Idle, Ending }

    private const float IntroDuration = 0.36f;
    private const float EndDuration = 0.45f;
    private const float RingRadius = 1.5f;
    private const float DashRadius = 1.66f;
    private const float GlowRadius = 1.78f;
    private const float HeartbeatPeriod = 1.12f;
    private const int ShardCount = 12;

    private class Orbiter
    {
        public SpriteRenderer renderer;
        public float angle;
        public float speed;
        public float phase;
        public float size;
    }

    private class Shard
    {
        public SpriteRenderer renderer;
        public Vector2 direction;
        public float delay;
        public float distance;
        public float spin;
        public float size;
        public Color color;
    }

    private AuraState state = AuraState.Intro;
    private float stateTime;
    private float idleTime;

    private Transform rig;
    private SpriteRenderer glow;
    private SpriteRenderer shieldRing;
    private SpriteRenderer dashedRing;
    private SpriteRenderer innerRing;
    private SpriteRenderer flashRing;
    private readonly List<Orbiter> orbiters = new List<Orbiter>();
    private readonly List<Shard> shards = new List<Shard>();
    private bool built;

    private void Awake()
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

        glow = PowerupVfx.CreateChild(transform, "Glow", PowerupVfx.Glow(2.2f, 128), PowerupVfx.WithAlpha(PowerupVfx.Pink, 0.24f));
        glow.transform.localPosition = new Vector3(0f, 0f, 0.05f);
        glow.transform.localScale = Vector3.one * GlowRadius;

        GameObject rigGo = new GameObject("Rig");
        rig = rigGo.transform;
        rig.SetParent(transform, false);

        shieldRing = PowerupVfx.CreateChild(rig, "ShieldRing", PowerupVfx.Ring(0.05f), PowerupVfx.WithAlpha(PowerupVfx.Pink, 0.95f));
        shieldRing.transform.localScale = Vector3.one * RingRadius;

        dashedRing = PowerupVfx.CreateChild(rig, "DashedRing", PowerupVfx.DashedRing(3, 0.55f, 0.045f), PowerupVfx.WithAlpha(PowerupVfx.PinkLight, 0.85f));
        dashedRing.transform.localScale = Vector3.one * DashRadius;

        innerRing = PowerupVfx.CreateChild(rig, "InnerRing", PowerupVfx.DashedRing(6, 0.22f, 0.03f), PowerupVfx.WithAlpha(PowerupVfx.PinkPale, 0.5f));
        innerRing.transform.localScale = Vector3.one * 1.18f;

        for (int i = 0; i < 3; i++)
        {
            SpriteRenderer sr = PowerupVfx.CreateChild(rig, "Sparkle" + i, PowerupVfx.Star4(0.5f), PowerupVfx.PinkPale);
            orbiters.Add(new Orbiter
            {
                renderer = sr,
                angle = i * (Mathf.PI * 2f / 3f),
                speed = 0.95f + i * 0.12f,
                phase = i * 2.1f,
                size = 0.2f + (i == 2 ? 0.045f : 0f)
            });
        }

        flashRing = PowerupVfx.CreateChild(transform, "FlashRing", PowerupVfx.Ring(0.035f), PowerupVfx.WithAlpha(PowerupVfx.PinkPale, 0f));
        flashRing.transform.localScale = Vector3.one * RingRadius;
        flashRing.enabled = false;

        BuildShards();
    }

    private void BuildShards()
    {
        for (int i = 0; i < ShardCount; i++)
        {
            Sprite shape;
            float size;
            switch (i % 3)
            {
                case 0:
                    shape = PowerupVfx.Diamond(128);
                    size = 0.16f;
                    break;
                case 1:
                    shape = PowerupVfx.Star4(0.5f, 128);
                    size = 0.15f;
                    break;
                default:
                    shape = PowerupVfx.Disc(64);
                    size = 0.085f;
                    break;
            }

            SpriteRenderer sr = PowerupVfx.CreateChild(transform, "Shard" + i, shape, PowerupVfx.PinkLight);
            sr.enabled = false;

            float angle = i * (Mathf.PI * 2f / ShardCount) + (i % 2 == 0 ? 0.12f : -0.1f);
            shards.Add(new Shard
            {
                renderer = sr,
                direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)),
                delay = (i % 4) * 0.014f,
                distance = 0.68f + (i % 3) * 0.19f,
                spin = (i % 2 == 0 ? 1f : -1f) * (160f + i * 14f),
                size = size,
                color = i % 3 == 1 ? PowerupVfx.PinkPale : PowerupVfx.PinkLight
            });
        }
    }

    public void PlayIntro()
    {
        Build();
        state = AuraState.Intro;
        stateTime = 0f;
        idleTime = 0f;
        HideShards();
        if (flashRing != null)
        {
            flashRing.enabled = false;
        }
        enabled = true;
    }

    public void PlayEnd()
    {
        Build();
        if (state == AuraState.Ending)
        {
            return;
        }
        state = AuraState.Ending;
        stateTime = 0f;
        ShowShards();
        flashRing.enabled = true;
    }

    private void ShowShards()
    {
        for (int i = 0; i < shards.Count; i++)
        {
            Shard s = shards[i];
            s.renderer.enabled = true;
            s.renderer.transform.localPosition = new Vector3(s.direction.x * 1.25f, s.direction.y * 1.25f, 0f);
            s.renderer.transform.localScale = Vector3.zero;
            s.renderer.color = s.color;
        }
    }

    private void HideShards()
    {
        for (int i = 0; i < shards.Count; i++)
        {
            shards[i].renderer.enabled = false;
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        stateTime += dt;

        if (state == AuraState.Intro)
        {
            UpdateIntro();
            if (stateTime >= IntroDuration)
            {
                state = AuraState.Idle;
                stateTime = 0f;
                idleTime = 0f;
                if (flashRing.enabled)
                {
                    flashRing.enabled = false;
                }
            }
            return;
        }

        if (state == AuraState.Idle)
        {
            idleTime += dt;
            UpdateIdle(dt);
            return;
        }

        UpdateEnd(dt);
    }

    private void UpdateIntro()
    {
        float t = Mathf.Clamp01(stateTime / IntroDuration);
        float pop = PowerupVfx.EaseOutBack(t, 2.2f);
        rig.localScale = Vector3.one * (0.15f + 0.85f * pop);
        rig.localRotation = Quaternion.Euler(0f, 0f, -50f * (1f - PowerupVfx.EaseOutCubic(t)));

        float eased = PowerupVfx.EaseOutCubic(t);
        glow.color = PowerupVfx.WithAlpha(PowerupVfx.Pink, Mathf.Lerp(0.62f, 0.24f, eased));
        glow.transform.localScale = Vector3.one * Mathf.Lerp(GlowRadius * 0.6f, GlowRadius, eased);

        float ft = Mathf.Clamp01(stateTime / 0.3f);
        flashRing.enabled = ft < 1f;
        if (flashRing.enabled)
        {
            float fs = Mathf.Lerp(RingRadius * 0.55f, RingRadius * 1.9f, PowerupVfx.EaseOutCubic(ft));
            flashRing.transform.localScale = Vector3.one * fs;
            flashRing.color = PowerupVfx.WithAlpha(PowerupVfx.PinkPale, (1f - ft) * 0.9f);
        }

        for (int i = 0; i < orbiters.Count; i++)
        {
            Orbiter o = orbiters[i];
            float local = Mathf.Clamp01((stateTime - 0.04f - i * 0.05f) / 0.16f);
            float s = o.size * PowerupVfx.EaseOutBack(local, 2.4f);
            Vector2 p = new Vector2(Mathf.Cos(o.angle), Mathf.Sin(o.angle)) * DashRadius;
            o.renderer.transform.localPosition = new Vector3(p.x, p.y, 0f);
            o.renderer.transform.localRotation = Quaternion.Euler(0f, 0f, o.angle * Mathf.Rad2Deg - 90f);
            o.renderer.transform.localScale = Vector3.one * s;
            o.renderer.color = PowerupVfx.WithAlpha(PowerupVfx.PinkPale, local);
        }
    }

    private void UpdateIdle(float dt)
    {
        float beat = Heartbeat(idleTime);
        rig.localScale = Vector3.one * (1f + 0.032f * beat);
        rig.localRotation = Quaternion.identity;

        shieldRing.color = PowerupVfx.WithAlpha(PowerupVfx.Pink, 0.82f + 0.18f * beat);
        dashedRing.transform.Rotate(0f, 0f, 36f * dt, Space.Self);
        dashedRing.color = PowerupVfx.WithAlpha(PowerupVfx.PinkLight, 0.78f + 0.22f * beat);
        innerRing.transform.Rotate(0f, 0f, -52f * dt, Space.Self);
        innerRing.color = PowerupVfx.WithAlpha(PowerupVfx.PinkPale, 0.38f + 0.25f * beat);

        glow.color = PowerupVfx.WithAlpha(PowerupVfx.Pink, 0.22f + 0.16f * beat);
        glow.transform.localScale = Vector3.one * (GlowRadius + 0.1f * beat);

        for (int i = 0; i < orbiters.Count; i++)
        {
            Orbiter o = orbiters[i];
            o.angle += o.speed * dt;
            float twinkle = 0.72f + 0.28f * Mathf.Sin(idleTime * 3.4f + o.phase);
            Vector2 p = new Vector2(Mathf.Cos(o.angle), Mathf.Sin(o.angle)) * DashRadius;
            o.renderer.transform.localPosition = new Vector3(p.x, p.y, 0f);
            o.renderer.transform.localRotation = Quaternion.Euler(0f, 0f, o.angle * Mathf.Rad2Deg + idleTime * 24f + o.phase * 20f);
            o.renderer.transform.localScale = Vector3.one * (o.size * twinkle);
            o.renderer.color = PowerupVfx.WithAlpha(PowerupVfx.PinkPale, 0.65f + 0.35f * twinkle);
        }
    }

    private void UpdateEnd(float dt)
    {
        float t = Mathf.Clamp01(stateTime / EndDuration);
        float outE = PowerupVfx.EaseOutCubic(t);
        float fade = 1f - t;

        rig.localScale = Vector3.one * (1f + 0.42f * outE);
        shieldRing.color = PowerupVfx.WithAlpha(PowerupVfx.Pink, 0.95f * fade * fade);
        dashedRing.transform.Rotate(0f, 0f, 180f * dt, Space.Self);
        dashedRing.color = PowerupVfx.WithAlpha(PowerupVfx.PinkLight, 0.85f * fade * fade);
        innerRing.transform.Rotate(0f, 0f, -220f * dt, Space.Self);
        innerRing.color = PowerupVfx.WithAlpha(PowerupVfx.PinkPale, 0.55f * fade * fade);
        glow.color = PowerupVfx.WithAlpha(PowerupVfx.Pink, 0.3f * fade);
        glow.transform.localScale = Vector3.one * (GlowRadius + 0.7f * outE);

        float ft = Mathf.Clamp01(stateTime / 0.34f);
        flashRing.enabled = ft < 1f;
        if (flashRing.enabled)
        {
            flashRing.transform.localScale = Vector3.one * Mathf.Lerp(RingRadius * 0.9f, RingRadius * 2.05f, PowerupVfx.EaseOutCubic(ft));
            flashRing.color = PowerupVfx.WithAlpha(PowerupVfx.PinkPale, (1f - ft) * 0.9f);
        }

        for (int i = 0; i < orbiters.Count; i++)
        {
            Orbiter o = orbiters[i];
            o.angle += o.speed * 2.4f * dt;
            float radius = DashRadius + 1.5f * outE;
            Vector2 p = new Vector2(Mathf.Cos(o.angle), Mathf.Sin(o.angle)) * radius;
            o.renderer.transform.localPosition = new Vector3(p.x, p.y, 0f);
            o.renderer.transform.localScale = Vector3.one * (o.size * Mathf.Lerp(1f, 0.2f, outE));
            o.renderer.color = PowerupVfx.WithAlpha(PowerupVfx.PinkPale, fade);
        }

        for (int i = 0; i < shards.Count; i++)
        {
            Shard s = shards[i];
            float local = Mathf.Clamp01((stateTime - s.delay) / 0.32f);
            float e = PowerupVfx.EaseOutCubic(local);
            float radius = 1.25f + s.distance * e;
            s.renderer.transform.localPosition = new Vector3(s.direction.x * radius, s.direction.y * radius, 0f);
            s.renderer.transform.localRotation = Quaternion.Euler(0f, 0f, s.spin * e);
            s.renderer.transform.localScale = Vector3.one * (s.size * (1f - 0.65f * e));
            s.renderer.color = PowerupVfx.WithAlpha(s.color, (1f - local) * (1f - local));
        }
    }

    private static float Heartbeat(float t)
    {
        float p = Mathf.Repeat(t, HeartbeatPeriod);
        float first = Mathf.Exp(-p * 9f);
        float second = p > 0.16f ? 0.6f * Mathf.Exp(-(p - 0.16f) * 11f) : 0f;
        return Mathf.Clamp01(first + second);
    }
}
