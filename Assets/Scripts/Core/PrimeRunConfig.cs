using UnityEngine;

namespace PrimeOut.Core
{
    [CreateAssetMenu(fileName = "PrimeRunConfig", menuName = "Prime Out/Run Config")]
    public sealed class PrimeRunConfig : ScriptableObject
    {
        [Header("Spawn")]
        [Min(0.15f)] public float initialSpawnInterval = 3.25f;
        [Min(0.1f)] public float minimumSpawnInterval = 1.2f;
        [Min(0f)] public float spawnAccelerationPerSecond = 0.02f;
        [Min(2)] public int minimumSpawnValue = 2;
        [Min(10)] public int maximumSpawnValue = 99;
        [Min(1)] public int initialTargetCount = 3;
        [Range(0f, 1f)] public float primeTargetChance = 0.2f;
        [Min(1)] public int maxFactorsPerTarget = 3;
        [Min(1)] public int maxRepeatedFactorCount = 2;

        [Header("Run")]
        [Min(1f)] public float startingTime = 60f;
        [Min(0f)] public float bonusTimeOnPrimeBank = 3f;
        [Min(0)] public int clearBonusScore = 25;
        [Min(0)] public int bankPrimeScore = 10;
        [Min(0)] public int successfulDivideScore = 5;
        [Range(0f, 0.95f)] public float newPrimeSlowFactor = 0.3f;
        [Min(0f)] public float newPrimeSlowDuration = 3f;
        [Min(0.5f)] public float primeLifetime = 5f;
        [Range(0f, 1f)] public float primeFadeStartNormalized = 0.45f;

        [Header("Inventory")]
        [Min(1)] public int maxInventorySize = 8;
        public int[] startingPrimes = { 2, 3, 5, 7 };
    }
}
