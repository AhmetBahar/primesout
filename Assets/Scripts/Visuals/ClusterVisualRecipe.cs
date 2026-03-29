using System.Collections.Generic;
using UnityEngine;

namespace PrimeOut.Visuals
{
    public sealed class ClusterVisualRecipe
    {
        public int currentValue;
        public bool isPrime;
        public float alpha = 1f;
        public PrimeVisualDefinition primeCore;
        public List<PrimeVisualDefinition> factors = new();
        public ThemeVisualDefinition theme;
    }
}
