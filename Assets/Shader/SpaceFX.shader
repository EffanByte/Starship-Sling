Shader "Custom/SpaceFX"
{
    Properties
    {
        _Intensity ("Intensity", Float) = 1.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            float _Intensity;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }

            float hash11(float p)
            {
                p = frac(p * 0.1031);
                p *= p + 33.33;
                p *= p + p;
                return frac(p);
            }

            float hash21(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            float2 hash22(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            float3 starColor(float seed)
            {
                return seed > 0.72 ? float3(0.68, 0.90, 1.0) : float3(0.95, 0.97, 1.0);
            }

            float3 sparkleStar(float2 q, float2 pos, float size, float phase, float speed, float t)
            {
                pos += float2(sin(t * 0.09 + phase), cos(t * 0.07 + phase)) * 0.0035;
                float2 d = q - pos;
                float r2 = dot(d, d);
                float tw = 0.58 + 0.42 * sin(t * speed + phase);

                float glow = exp(-r2 / (size * 1.75 * size * 1.75)) * 0.16;
                float core = exp(-r2 / (size * 0.36 * size * 0.36)) * 1.15;
                float arms = exp(-(d.x * d.x) / (size * 2.25 * size * 2.25) - (d.y * d.y) / (size * 0.11 * size * 0.11))
                           + exp(-(d.y * d.y) / (size * 2.25 * size * 2.25) - (d.x * d.x) / (size * 0.11 * size * 0.11));

                float inten = (core + glow + arms * 1.15) * tw;
                float hue = hash11(phase * 7.13);
                float3 col = hue > 0.68 ? float3(0.66, 0.90, 1.0) : float3(0.94, 0.97, 1.0);
                return col * inten;
            }

            #define HERO_STAR(x, y, s, ph, sp) acc += sparkleStar(q, float2(x, y), s, ph, sp, t);

            float3 heroStars(float2 q, float t)
            {
                float3 acc = 0;
                HERO_STAR(-0.1575, 0.280, 0.0037, 0.6, 0.65)
                HERO_STAR( 0.1460, 0.340, 0.0030, 2.1, 0.80)
                HERO_STAR( 0.0450, 0.160, 0.0044, 4.0, 0.55)
                HERO_STAR(-0.0675, 0.030, 0.0035, 5.2, 0.72)
                HERO_STAR( 0.1238,-0.060, 0.0028, 1.3, 0.88)
                HERO_STAR(-0.1350,-0.180, 0.0040, 3.3, 0.60)
                HERO_STAR( 0.0788,-0.280, 0.0031, 0.2, 0.78)
                HERO_STAR(-0.0450,-0.400, 0.0033, 2.8, 0.68)
                return acc;
            }

            float3 dustLayer(float2 q, float t, float2 cell, float2 seedOffset, float density, float sizeMin, float sizeMax, float bright)
            {
                float2 g = q / cell + seedOffset;
                float2 id = floor(g);
                float2 f = frac(g);
                float3 acc = 0;
                for (int oy = -1; oy <= 1; oy++)
                {
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        float2 cid = id + float2(ox, oy);
                        float h = hash21(cid);
                        if (h > density) continue;
                        float2 rnd = hash22(cid * 1.37 + 3.11);
                        float2 pos = float2(ox, oy) + rnd;
                        float2 d = (f - pos) * cell;
                        float sz = lerp(sizeMin, sizeMax, hash21(cid + 9.17));
                        float d2 = dot(d, d);
                        float tw = 0.55 + 0.45 * sin(t * (0.5 + 1.3 * hash21(cid + 4.3)) + h * 6.2831);
                        float v = exp(-d2 / (sz * sz)) * tw * bright;
                        acc += starColor(hash21(cid + 7.7)) * v;
                    }
                }
                return acc;
            }

            float3 meteor(float2 q, float t, float period, float offset, float seed, float speed, float tailLen, float width)
            {
                float tt = t + offset;
                float cyc = floor(tt / period);
                float tf = frac(tt / period) * period;
                float life = 1.15;
                if (tf > life) return 0;
                float p = tf / life;

                float2 rnd = hash22(float2(cyc * 1.71 + seed, seed * 3.13 + cyc));
                float side = hash11(seed + cyc * 2.37) < 0.7 ? 1.0 : -1.0;
                float2 dir = normalize(float2(side, -0.70));
                float2 start = float2(lerp(-0.26, 0.22, rnd.x), lerp(-0.12, 0.40, rnd.y));

                float2 head = start + dir * (p * speed);
                float grow = smoothstep(0.0, 0.28, p);
                float2 tail = head - dir * tailLen * grow;

                float2 pa = q - tail;
                float2 ba = head - tail;
                float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
                float2 nearPt = tail + ba * h;
                float dist = length(q - nearPt);

                float w = width * (1.0 - 0.25 * p);
                float fade = smoothstep(0.0, 0.12, p) * (1.0 - smoothstep(0.72, 1.0, p));

                float trail = exp(-(dist * dist) / (w * w)) * pow(h, 2.3) * 1.35;
                float hd = length(q - head);
                float headGlow = exp(-(hd * hd) / (w * w * 16.0)) * 0.55 + exp(-(hd * hd) / (w * w * 0.8)) * 1.5;
                float total = (trail + headGlow * 0.68) * fade;

                float3 col = side > 0.0 ? float3(0.86, 0.95, 1.0) : float3(0.74, 0.92, 1.0);
                return col * total;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y;
                float2 q = float2((i.uv.x - 0.5) * 0.5625, (i.uv.y - 0.5));
                float3 col = 0;

                // sparse dust stars, two layering densities
                col += dustLayer(q, t, float2(0.045, 0.080), float2(1.3, 2.7), 0.55, 0.00050, 0.00110, 0.62);
                col += dustLayer(q, t, float2(0.080, 0.135), float2(4.1, 8.3), 0.40, 0.00070, 0.00135, 0.50);

                // a few large twinkling sparkle stars
                col += heroStars(q, t);

                // periodic shooting stars
                col += meteor(q, t, 4.3, 0.6, 2.0, 0.16, 0.15, 0.0013);
                col += meteor(q, t, 6.1, 3.4, 5.0, 0.19, 0.18, 0.0015);
                col += meteor(q, t, 8.3, 1.8, 9.0, 0.22, 0.21, 0.0017);

                col = max(col, 0.0);
                return fixed4(col * _Intensity * i.color.rgb, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
