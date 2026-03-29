using System;
using UnityEngine;

namespace PrimeOut.Visuals
{
    [Serializable]
    public sealed class ThemeVisualDefinition
    {
        public string themeId = "sugar_seeds";
        public Color cardShadowColor = new(0.37f, 0.25f, 0.16f, 0.24f);
        public Color highlightColor = new(1f, 0.97f, 0.91f, 0.92f);
        public Color linkColor = new(0.79f, 0.63f, 0.49f, 0.92f);
        public Color sparkleColor = new(1f, 0.98f, 0.88f, 0.65f);
    }
}
