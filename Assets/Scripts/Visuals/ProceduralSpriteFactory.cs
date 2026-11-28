using System.Collections.Generic;
using UnityEngine;

namespace CerdasHitung.Visuals
{
    /// <summary>
    /// Generates crisp anti-aliased 2D flat vector-style sprites at runtime (rounded cards, circles,
    /// hearts, stars, lightning, cracks, rainbow bar) with zero external asset dependencies.
    /// </summary>
    public static class ProceduralSpriteFactory
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite GetRoundedRect(int size = 128, float radiusPx = 24f)
        {
            string key = $"rr_{size}_{radiusPx}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            var tex = CreateTexture(size, size);
            float half = size * 0.5f;
            float r = Mathf.Clamp(radiusPx, 2f, half - 2f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - half) - (half - r - 1f);
                    float dy = Mathf.Abs(y + 0.5f - half) - (half - r - 1f);
                    float dist = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f))
                                 + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
                    float alpha = Mathf.Clamp01(0.5f - dist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            float border = Mathf.Min(r + 2f, half - 2f);
            Sprite sprite = Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(border, border, border, border));
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetCircle(int size = 128)
        {
            string key = $"circle_{size}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            var tex = CreateTexture(size, size);
            float half = size * 0.5f;
            float r = half - 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - half;
                    float dy = y + 0.5f - half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) - r;
                    float alpha = Mathf.Clamp01(0.5f - dist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetTrapezoid(int width = 256, int height = 220, float topRatio = 0.45f)
        {
            string key = $"trap_{width}_{height}_{topRatio}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            var tex = CreateTexture(width, height);
            for (int y = 0; y < height; y++)
            {
                float t = (float)y / (height - 1); // 0 bottom, 1 top
                float halfW = Mathf.Lerp(width * 0.48f, width * 0.5f * topRatio, t);
                float cx = width * 0.5f;
                for (int x = 0; x < width; x++)
                {
                    float dist = Mathf.Abs(x + 0.5f - cx) - halfW;
                    float alpha = Mathf.Clamp01(0.5f - dist);
                    if (y < 2 || y > height - 3) alpha *= 0.5f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetHeart(int size = 128)
        {
            string key = $"heart_{size}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            var tex = CreateTexture(size, size);
            for (int y = 0; y < size; y++)
            {
                float ny = (y / (float)size) * 2.5f - 1.15f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x / (float)size) * 2.5f - 1.25f;
                    float a = nx * nx + ny * ny - 1f;
                    float val = a * a * a - nx * nx * ny * ny * ny;
                    float alpha = val <= 0f ? 1f : Mathf.Clamp01(1f - val * 18f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetStar(int size = 128)
        {
            string key = $"star_{size}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            var tex = CreateTexture(size, size);
            float half = size * 0.5f;
            float outerR = half * 0.9f;
            float innerR = outerR * 0.44f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - half;
                    float dy = y + 0.5f - half;
                    float angle = Mathf.Atan2(dy, dx) - Mathf.PI * 0.5f;
                    float sector = Mathf.PI * 2f / 5f;
                    float a = Mathf.Repeat(angle, sector);
                    if (a > sector * 0.5f) a = sector - a;
                    float maxR = Mathf.Lerp(outerR, innerR, a / (sector * 0.5f));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) - maxR;
                    float alpha = Mathf.Clamp01(0.5f - dist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetSmileArc(int width = 96, int height = 48, bool inverted = false)
        {
            string key = $"smile_{width}_{height}_{inverted}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            var tex = CreateTexture(width, height);
            float cx = width * 0.5f;
            float cy = inverted ? height * 0.15f : height * 0.85f;
            float radius = width * 0.34f;
            float thickness = 4.5f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = x + 0.5f - cx;
                    float dy = y + 0.5f - cy;
                    bool halfCheck = inverted ? dy >= 0f : dy <= 0f;
                    if (!halfCheck || Mathf.Abs(dx) > radius * 0.9f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    float dist = Mathf.Abs(Mathf.Sqrt(dx * dx + dy * dy) - radius) - thickness;
                    float alpha = Mathf.Clamp01(0.5f - dist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetLightningBolt(int width = 96, int height = 192)
        {
            string key = $"bolt_{width}_{height}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            var tex = CreateTexture(width, height);
            Vector2[] poly =
            {
                new Vector2(0.58f * width, 0.98f * height),
                new Vector2(0.22f * width, 0.48f * height),
                new Vector2(0.52f * width, 0.48f * height),
                new Vector2(0.32f * width, 0.02f * height),
                new Vector2(0.80f * width, 0.56f * height),
                new Vector2(0.50f * width, 0.56f * height)
            };

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool inside = PointInPolygon(new Vector2(x + 0.5f, y + 0.5f), poly);
                    tex.SetPixel(x, y, inside ? Color.white : Color.clear);
                }
            }
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetRainbowBar(int width = 256, int height = 16)
        {
            string key = $"rainbow_{width}_{height}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

            Color[] stops =
            {
                NaturePalette.OpAdd,
                NaturePalette.OpSub,
                NaturePalette.GoldStar,
                NaturePalette.OpMul,
                NaturePalette.OpDiv,
                NaturePalette.OpMix
            };

            var tex = CreateTexture(width, height);
            for (int x = 0; x < width; x++)
            {
                float t = (float)x / (width - 1) * (stops.Length - 1);
                int idx = Mathf.Min(stops.Length - 2, Mathf.FloorToInt(t));
                Color c = Color.Lerp(stops[idx], stops[idx + 1], t - idx);
                for (int y = 0; y < height; y++)
                {
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = sprite;
            return sprite;
        }

        private static Texture2D CreateTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            return tex;
        }

        private static bool PointInPolygon(Vector2 p, Vector2[] poly)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                    (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
                {
                    inside = !inside;
                }
            }
            return inside;
        }
    }
}
