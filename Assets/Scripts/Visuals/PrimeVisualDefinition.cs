using System;
using UnityEngine;

namespace PrimeOut.Visuals
{
    [Serializable]
    public sealed class PrimeVisualDefinition
    {
        public int primeValue;
        public PrimeShapeFamily shapeFamily;
        public PrimeRarityTier rarityTier;
        public Color primaryColor = Color.white;
        public Color secondaryColor = Color.gray;
        [Range(0.75f, 1.5f)] public float baseScale = 1f;
        [Range(0f, 1f)] public float glowStrength = 0.35f;
    }
}
