using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PrimeOut.Core
{
    public static class PrimeSpawnGenerator
    {
        public static int GenerateTargetValue(
            IReadOnlyList<int> activePrimes,
            int minValue,
            int maxValue,
            float primeTargetChance,
            int maxFactorsPerTarget,
            int maxRepeatedFactorCount)
        {
            List<int> validPrimes = activePrimes
                .Where(prime => PrimeMath.IsPrime(prime) && prime <= maxValue)
                .Distinct()
                .OrderBy(prime => prime)
                .ToList();

            if (validPrimes.Count == 0)
            {
                return Mathf.Max(2, minValue);
            }

            if (Random.value < primeTargetChance)
            {
                return PickPrimeTarget(validPrimes, minValue);
            }

            int generatedComposite = TryGenerateComposite(validPrimes, minValue, maxValue, maxFactorsPerTarget, maxRepeatedFactorCount);
            if (generatedComposite > 0)
            {
                return generatedComposite;
            }

            return PickPrimeTarget(validPrimes, minValue);
        }

        private static int PickPrimeTarget(List<int> validPrimes, int minValue)
        {
            List<int> preferred = validPrimes.Where(prime => prime >= minValue).ToList();
            List<int> source = preferred.Count > 0 ? preferred : validPrimes;
            return source[Random.Range(0, source.Count)];
        }

        private static int TryGenerateComposite(
            List<int> validPrimes,
            int minValue,
            int maxValue,
            int maxFactorsPerTarget,
            int maxRepeatedFactorCount)
        {
            for (int attempt = 0; attempt < 64; attempt++)
            {
                int targetFactorCount = Random.Range(2, maxFactorsPerTarget + 1);
                int value = 1;
                Dictionary<int, int> counts = new();

                for (int factorIndex = 0; factorIndex < targetFactorCount; factorIndex++)
                {
                    List<int> candidates = validPrimes
                        .Where(prime =>
                        {
                            int currentCount = counts.TryGetValue(prime, out int existing) ? existing : 0;
                            return currentCount < maxRepeatedFactorCount && value <= maxValue / prime;
                        })
                        .ToList();

                    if (candidates.Count == 0)
                    {
                        break;
                    }

                    int chosenPrime = candidates[Random.Range(0, candidates.Count)];
                    value *= chosenPrime;
                    counts[chosenPrime] = counts.TryGetValue(chosenPrime, out int existingCount)
                        ? existingCount + 1
                        : 1;
                }

                if (value >= minValue && value <= maxValue && !PrimeMath.IsPrime(value))
                {
                    return value;
                }
            }

            return 0;
        }
    }
}
