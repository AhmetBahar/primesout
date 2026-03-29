using System;
using UnityEngine;

namespace PrimeOut.Core
{
    [Serializable]
    public sealed class PrimeTarget
    {
        private bool _wasPrimeLastTick;

        public PrimeTarget(int startingValue)
        {
            CurrentValue = startingValue;
            _wasPrimeLastTick = IsPrime;
        }

        public int CurrentValue { get; private set; }
        public bool IsPrime => PrimeMath.IsPrime(CurrentValue);
        public float PrimeAge { get; private set; }

        public bool TryApplyPrime(int prime)
        {
            if (!PrimeMath.TryDivide(CurrentValue, prime, out int reducedValue))
            {
                return false;
            }

            CurrentValue = reducedValue;
            if (!IsPrime)
            {
                PrimeAge = 0f;
            }

            _wasPrimeLastTick = IsPrime;
            return true;
        }

        public bool Tick(float deltaTime, float primeLifetime)
        {
            bool isPrime = IsPrime;
            if (isPrime)
            {
                if (!_wasPrimeLastTick)
                {
                    PrimeAge = 0f;
                }

                PrimeAge += deltaTime;
                _wasPrimeLastTick = true;
                return PrimeAge >= primeLifetime;
            }

            PrimeAge = 0f;
            _wasPrimeLastTick = false;
            return false;
        }

        public float GetPrimeVisibility(float primeLifetime, float fadeStartNormalized)
        {
            if (!IsPrime || primeLifetime <= 0f)
            {
                return 1f;
            }

            float fadeStart = primeLifetime * fadeStartNormalized;
            if (PrimeAge <= fadeStart)
            {
                return 1f;
            }

            float fadeDuration = Mathf.Max(0.01f, primeLifetime - fadeStart);
            float faded = 1f - ((PrimeAge - fadeStart) / fadeDuration);
            return Mathf.Clamp01(faded);
        }
    }
}
