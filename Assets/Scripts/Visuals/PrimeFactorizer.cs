using System.Collections.Generic;
using PrimeOut.Core;

namespace PrimeOut.Visuals
{
    public static class PrimeFactorizer
    {
        public static List<int> Factorize(int value)
        {
            List<int> factors = new();
            if (value < 2)
            {
                return factors;
            }

            int remainder = value;
            for (int candidate = 2; candidate * candidate <= remainder; candidate++)
            {
                while (remainder % candidate == 0)
                {
                    factors.Add(candidate);
                    remainder /= candidate;
                }
            }

            if (remainder > 1)
            {
                factors.Add(remainder);
            }

            if (factors.Count == 0 && PrimeMath.IsPrime(value))
            {
                factors.Add(value);
            }

            return factors;
        }
    }
}
