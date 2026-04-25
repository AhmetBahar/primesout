using System.Collections.Generic;
using UnityEngine;

namespace PrimeOut.Visuals
{
    public static class PrimeShapeSpriteFactory
    {
        private const int TextureSize = 128;
        private static readonly Dictionary<PrimeShapeFamily, Sprite> ShapeSprites = new();
        private static readonly Dictionary<PrimeShapeFamily, Sprite> CoreSprites = new();
        private static Sprite _softSprite;

        public static Sprite GetShapeSprite(PrimeShapeFamily family)
        {
            if (!ShapeSprites.TryGetValue(family, out Sprite sprite))
            {
                sprite = CreateSprite(family, false);
                ShapeSprites.Add(family, sprite);
            }

            return sprite;
        }

        public static Sprite GetCoreSprite(PrimeShapeFamily family)
        {
            if (!CoreSprites.TryGetValue(family, out Sprite sprite))
            {
                sprite = CreateSprite(family, true);
                CoreSprites.Add(family, sprite);
            }

            return sprite;
        }

        public static Sprite GetSoftSprite()
        {
            _softSprite ??= CreateSprite(PrimeShapeFamily.Soft, false);
            return _softSprite;
        }

        private static Sprite CreateSprite(PrimeShapeFamily family, bool core)
        {
            Texture2D texture = new(TextureSize, TextureSize, TextureFormat.ARGB32, false)
            {
                name = $"PrimeShape_{family}_{(core ? "Core" : "Body")}",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    Vector2 point = new(
                        ((x + 0.5f) / TextureSize) * 2f - 1f,
                        ((y + 0.5f) / TextureSize) * 2f - 1f);

                    float alpha = CalculateAlpha(family, point, core);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, TextureSize, TextureSize), new Vector2(0.5f, 0.5f), TextureSize);
        }

        private static float CalculateAlpha(PrimeShapeFamily family, Vector2 point, bool core)
        {
            float radius = point.magnitude;
            float boundary = family switch
            {
                PrimeShapeFamily.Soft => 0.82f + 0.03f * Mathf.Sin(point.y * 5f),
                PrimeShapeFamily.Prism => PolygonBoundary(point, 6, 0.9f, Mathf.PI / 6f),
                PrimeShapeFamily.Star => StarBoundary(point, 5, 0.92f, 0.55f, -Mathf.PI / 2f),
                PrimeShapeFamily.Ancient => PolygonBoundary(point, 8, 0.9f, Mathf.PI / 8f),
                _ => 0.85f
            };

            if (core)
            {
                boundary *= family == PrimeShapeFamily.Star ? 0.58f : 0.52f;
            }

            float edge = Mathf.Clamp01((boundary - radius) / 0.035f);

            if (family == PrimeShapeFamily.Ancient && !core)
            {
                float innerBoundary = 0.35f + 0.06f * Mathf.Cos(Mathf.Atan2(point.y, point.x) * 8f);
                float innerFade = Mathf.Clamp01((radius - innerBoundary) / 0.035f);
                edge *= Mathf.Lerp(0.55f, 1f, innerFade);
            }

            return edge;
        }

        private static float PolygonBoundary(Vector2 point, int sides, float radius, float rotation)
        {
            float theta = Mathf.Atan2(point.y, point.x) + rotation;
            float sector = Mathf.PI * 2f / sides;
            float centered = Mathf.Repeat(theta + sector * 0.5f, sector) - sector * 0.5f;
            return radius * Mathf.Cos(sector * 0.5f) / Mathf.Max(0.2f, Mathf.Cos(centered));
        }

        private static float StarBoundary(Vector2 point, int points, float outerRadius, float innerRadius, float rotation)
        {
            float theta = Mathf.Atan2(point.y, point.x) + rotation;
            float sector = Mathf.PI / points;
            float blend = Mathf.Abs(Mathf.Repeat(theta, sector * 2f) - sector) / sector;
            return Mathf.Lerp(innerRadius, outerRadius, blend);
        }
    }
}
