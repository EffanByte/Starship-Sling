using System;
using System.Collections.Generic;
using UnityEngine;

public static class PowerupVfx
{
    public static readonly Color Pink = new Color(1f, 0.29f, 0.553f, 1f);
    public static readonly Color PinkLight = new Color(1f, 0.565f, 0.718f, 1f);
    public static readonly Color PinkPale = new Color(1f, 0.86f, 0.93f, 1f);
    public static readonly Color Amber = new Color(1f, 0.698f, 0.196f, 1f);
    public static readonly Color AmberLight = new Color(1f, 0.812f, 0.443f, 1f);
    public static readonly Color AmberPale = new Color(0.992f, 0.882f, 0.608f, 1f);
    public static readonly Color AmberDeep = new Color(1f, 0.47f, 0.12f, 1f);
    public static readonly Color Blue = new Color(0.255f, 0.745f, 1f, 1f);
    public static readonly Color BlueLight = new Color(0.553f, 0.816f, 1f, 1f);
    public static readonly Color BluePale = new Color(0.792f, 0.933f, 0.996f, 1f);
    public static readonly Color BlueDeep = new Color(0.22f, 0.44f, 0.95f, 1f);
    public static readonly Color White = Color.white;

    private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

    public static float EaseOutCubic(float t)
    {
        t = Mathf.Clamp01(t);
        float u = 1f - t;
        return 1f - u * u * u;
    }

    public static float EaseOutQuad(float t)
    {
        t = Mathf.Clamp01(t);
        float u = 1f - t;
        return 1f - u * u;
    }

    public static float EaseOutBack(float t, float overshoot = 1.70158f)
    {
        t = Mathf.Clamp01(t);
        float c3 = overshoot + 1f;
        float u = t - 1f;
        return 1f + c3 * u * u * u + overshoot * u * u;
    }

    public static Color WithAlpha(Color c, float a)
    {
        c.a = a;
        return c;
    }

    public static SpriteRenderer CreateChild(Transform parent, string name, Sprite sprite, Color color, int sortingOrder = 0)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return sr;
    }

    public static Transform CreateParentSpaceChild(Transform host)
    {
        GameObject go = new GameObject("VfxSpace");
        Transform t = go.transform;
        t.SetParent(host, false);
        t.localRotation = Quaternion.Inverse(host.localRotation);
        Vector3 s = host.localScale;
        t.localScale = new Vector3(
            Mathf.Abs(s.x) > 1e-5f ? 1f / s.x : 1f,
            Mathf.Abs(s.y) > 1e-5f ? 1f / s.y : 1f,
            Mathf.Abs(s.z) > 1e-5f ? 1f / s.z : 1f);
        return t;
    }

    private static Sprite Build(string key, int size, Func<float, float, float> coverage)
    {
        if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
        {
            return cached;
        }

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.name = key;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        tex.hideFlags = HideFlags.HideAndDontSave;

        Color32[] pixels = new Color32[size * size];
        float step = 2f / (size - 1);
        for (int y = 0; y < size; y++)
        {
            float ny = y * step - 1f;
            int row = y * size;
            for (int x = 0; x < size; x++)
            {
                float nx = x * step - 1f;
                float a = coverage(nx, ny);
                pixels[row + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);

        Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size * 0.5f);
        sprite.name = key;
        sprite.hideFlags = HideFlags.HideAndDontSave;
        Cache[key] = sprite;
        return sprite;
    }

    private static Sprite BuildPolygon(string key, int size, Vector2[] points)
    {
        if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
        {
            return cached;
        }

        const int samples = 3;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.name = key;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        tex.hideFlags = HideFlags.HideAndDontSave;

        Color32[] pixels = new Color32[size * size];
        float cell = 2f / size;
        float invSamples = 1f / (samples * samples);
        for (int y = 0; y < size; y++)
        {
            int row = y * size;
            for (int x = 0; x < size; x++)
            {
                float cov = 0f;
                for (int sy = 0; sy < samples; sy++)
                {
                    float py = -1f + (y + (sy + 0.5f) / samples) * cell;
                    for (int sx = 0; sx < samples; sx++)
                    {
                        float px = -1f + (x + (sx + 0.5f) / samples) * cell;
                        if (PointInPolygon(px, py, points))
                        {
                            cov += 1f;
                        }
                    }
                }
                pixels[row + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(cov * invSamples * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);

        Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size * 0.5f);
        sprite.name = key;
        sprite.hideFlags = HideFlags.HideAndDontSave;
        Cache[key] = sprite;
        return sprite;
    }

    private static bool PointInPolygon(float x, float y, Vector2[] pts)
    {
        bool inside = false;
        int n = pts.Length;
        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            Vector2 pi = pts[i];
            Vector2 pj = pts[j];
            if (((pi.y > y) != (pj.y > y)) &&
                (x < (pj.x - pi.x) * (y - pi.y) / (pj.y - pi.y) + pi.x))
            {
                inside = !inside;
            }
        }
        return inside;
    }

    public static Sprite Disc(int size = 256)
    {
        string key = "disc_" + size;
        float px = 2f / size;
        return Build(key, size, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            return Mathf.Clamp01((1f - r) / px + 0.5f);
        });
    }

    public static Sprite Ring(float thickness, int size = 256)
    {
        thickness = Mathf.Clamp(thickness, 0.008f, 0.9f);
        string key = "ring_" + thickness.ToString("F3") + "_" + size;
        float px = 2f / size;
        float center = 1f - thickness * 0.5f;
        float half = thickness * 0.5f;
        return Build(key, size, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            float d = Mathf.Abs(r - center);
            return Mathf.Clamp01((half - d) / px + 0.5f);
        });
    }

    public static Sprite DashedRing(int segments, float duty, float thickness, int size = 256)
    {
        segments = Mathf.Max(1, segments);
        duty = Mathf.Clamp(duty, 0.05f, 0.98f);
        thickness = Mathf.Clamp(thickness, 0.008f, 0.9f);
        string key = "dash_" + segments + "_" + duty.ToString("F2") + "_" + thickness.ToString("F3") + "_" + size;
        float px = 2f / size;
        float center = 1f - thickness * 0.5f;
        float half = thickness * 0.5f;
        return Build(key, size, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            float d = Mathf.Abs(r - center);
            float band = Mathf.Clamp01((half - d) / px + 0.5f);
            if (band <= 0f)
            {
                return 0f;
            }

            float ang = Mathf.Atan2(y, x) / (2f * Mathf.PI) + 0.5f;
            float cell = ang * segments;
            float f = cell - Mathf.Floor(cell);
            float dist = Mathf.Abs(f - 0.5f);
            float edge = duty * 0.5f;
            float angularPx = px * segments / (2f * Mathf.PI * Mathf.Max(r, 0.05f));
            float mask = Mathf.Clamp01((edge - dist) / Mathf.Max(angularPx, 1e-4f) + 0.5f);
            return band * mask;
        });
    }

    public static Sprite Glow(float power = 2f, int size = 128)
    {
        string key = "glow_" + power.ToString("F2") + "_" + size;
        return Build(key, size, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            float k = Mathf.Clamp01(1f - r);
            return Mathf.Pow(k, power);
        });
    }

    public static Sprite Diamond(int size = 128)
    {
        string key = "diamond_" + size;
        float px = 2f / size;
        return Build(key, size, (x, y) =>
        {
            float f = Mathf.Abs(x) + Mathf.Abs(y);
            return Mathf.Clamp01((1f - f) / (1.41421356f * px) + 0.5f);
        });
    }

    public static Sprite Square(int size = 64)
    {
        string key = "square_" + size;
        float px = 2f / size;
        return Build(key, size, (x, y) =>
        {
            float d = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
            return Mathf.Clamp01((1f - d) / px + 0.5f);
        });
    }

    public static Sprite Star4(float waist = 0.52f, int size = 256)
    {
        waist = Mathf.Clamp(waist, 0.25f, 0.95f);
        string key = "star4_" + waist.ToString("F2") + "_" + size;
        float px = 2f / size;
        return Build(key, size, (x, y) =>
        {
            float ax = Mathf.Abs(x);
            float ay = Mathf.Abs(y);
            float f = Mathf.Pow(ax, waist) + Mathf.Pow(ay, waist);
            if (f <= 1e-4f)
            {
                return 1f;
            }

            float gx = ax < 1e-5f ? 0f : waist * Mathf.Pow(ax, waist - 1f);
            float gy = ay < 1e-5f ? 0f : waist * Mathf.Pow(ay, waist - 1f);
            float grad = Mathf.Sqrt(gx * gx + gy * gy);
            float d = (1f - f) / Mathf.Max(grad, 1e-4f);
            return Mathf.Clamp01(d / px + 0.5f);
        });
    }

    public static Sprite Pill(int size = 128)
    {
        string key = "pill_" + size;
        float px = 2f / size;
        const float radius = 0.42f;
        float segHalf = 1f - radius;
        return Build(key, size, (x, y) =>
        {
            float dy = Mathf.Max(Mathf.Abs(y) - segHalf, 0f);
            float d = Mathf.Sqrt(x * x + dy * dy) - radius;
            return Mathf.Clamp01(0.5f - d / px);
        });
    }

    public static Sprite Burst(int spikes, float innerRatio = 0.4f, int size = 256)
    {
        spikes = Mathf.Max(3, spikes);
        innerRatio = Mathf.Clamp(innerRatio, 0.12f, 0.85f);
        string key = "burst_" + spikes + "_" + innerRatio.ToString("F2") + "_" + size;
        if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
        {
            return cached;
        }

        Vector2[] pts = new Vector2[spikes * 2];
        for (int i = 0; i < spikes * 2; i++)
        {
            float ang = (i / (spikes * 2f)) * Mathf.PI * 2f + Mathf.PI * 0.5f;
            float rad = (i % 2 == 0) ? 0.96f : 0.96f * innerRatio;
            pts[i] = new Vector2(Mathf.Cos(ang) * rad, Mathf.Sin(ang) * rad);
        }
        return BuildPolygon(key, size, pts);
    }

    public static Sprite Bolt(int size = 256)
    {
        string key = "bolt_" + size;
        if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
        {
            return cached;
        }

        Vector2[] pts =
        {
            new Vector2(0.25f, 0.94f),
            new Vector2(-0.55f, 0.04f),
            new Vector2(-0.02f, 0.04f),
            new Vector2(-0.30f, -0.94f),
            new Vector2(0.55f, -0.06f),
            new Vector2(0.08f, -0.06f),
        };
        return BuildPolygon(key, size, pts);
    }

    public static Sprite Triangle(int size = 64)
    {
        string key = "triangle_" + size;
        if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
        {
            return cached;
        }

        Vector2[] pts =
        {
            new Vector2(0f, 0.88f),
            new Vector2(0.82f, -0.62f),
            new Vector2(-0.82f, -0.62f),
        };
        return BuildPolygon(key, size, pts);
    }
}
