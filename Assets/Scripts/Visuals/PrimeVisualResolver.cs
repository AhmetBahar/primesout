using UnityEngine;

namespace PrimeOut.Visuals
{
    public static class PrimeVisualResolver
    {
        public static PrimeVisualDefinition BuildPrimeDefinition(int primeValue)
        {
            return new PrimeVisualDefinition
            {
                primeValue = primeValue,
                shapeFamily = ResolveShapeFamily(primeValue),
                rarityTier = ResolveRarity(primeValue),
                primaryColor = ResolvePrimaryColor(primeValue),
                secondaryColor = ResolveSecondaryColor(primeValue),
                baseScale = ResolveScale(primeValue),
                glowStrength = ResolveGlow(primeValue)
            };
        }

        public static PrimeShapeFamily ResolveShapeFamily(int primeValue)
        {
            if (primeValue <= 5) return PrimeShapeFamily.Soft;
            if (primeValue <= 13) return PrimeShapeFamily.Prism;
            if (primeValue <= 23) return PrimeShapeFamily.Star;
            return PrimeShapeFamily.Ancient;
        }

        public static PrimeRarityTier ResolveRarity(int primeValue)
        {
            if (primeValue <= 7) return PrimeRarityTier.Common;
            if (primeValue <= 19) return PrimeRarityTier.Uncommon;
            if (primeValue <= 43) return PrimeRarityTier.Rare;
            return PrimeRarityTier.Epic;
        }

        public static Color ResolvePrimaryColor(int primeValue)
        {
            return primeValue switch
            {
                2 => new Color(0.95f, 0.45f, 0.43f, 1f),
                3 => new Color(0.96f, 0.66f, 0.36f, 1f),
                5 => new Color(0.98f, 0.84f, 0.45f, 1f),
                7 => new Color(0.54f, 0.81f, 0.67f, 1f),
                11 => new Color(0.42f, 0.72f, 0.74f, 1f),
                13 => new Color(0.57f, 0.61f, 0.88f, 1f),
                17 => new Color(0.78f, 0.56f, 0.89f, 1f),
                19 => new Color(0.87f, 0.49f, 0.76f, 1f),
                _ => ResolveGeneratedGemColor(primeValue)
            };
        }

        public static Color ResolveSecondaryColor(int primeValue)
        {
            Color primary = ResolvePrimaryColor(primeValue);
            return Color.Lerp(primary, new Color(0.99f, 0.95f, 0.88f, 1f), 0.38f);
        }

        public static float ResolveScale(int primeValue)
        {
            if (primeValue <= 7) return 0.92f;
            if (primeValue <= 19) return 1f;
            if (primeValue <= 43) return 1.08f;
            return 1.16f;
        }

        public static float ResolveGlow(int primeValue)
        {
            if (primeValue <= 7) return 0.28f;
            if (primeValue <= 19) return 0.38f;
            if (primeValue <= 43) return 0.48f;
            return 0.62f;
        }

        private static Color ResolveGeneratedGemColor(int primeValue)
        {
            float hue = Mathf.Repeat(primeValue * 0.173f, 1f);
            float saturation = primeValue > 89 ? 0.38f : 0.48f;
            float value = primeValue > 89 ? 0.98f : 0.9f;
            Color color = Color.HSVToRGB(hue, saturation, value);
            color.a = 1f;
            return color;
        }
    }
}
