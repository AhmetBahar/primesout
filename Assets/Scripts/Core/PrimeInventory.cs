using System;
using System.Collections.Generic;
using System.Linq;

namespace PrimeOut.Core
{
    [Serializable]
    public sealed class PrimeInventory
    {
        private readonly List<int> _primes = new();
        private int _capacity;

        public IReadOnlyList<int> Primes => _primes;
        public int Capacity => _capacity;

        public void Reset(int capacity, IEnumerable<int> startingPrimes)
        {
            _capacity = capacity;
            _primes.Clear();

            foreach (int prime in startingPrimes.Where(PrimeMath.IsPrime))
            {
                if (_primes.Count >= _capacity)
                {
                    break;
                }

                _primes.Add(prime);
            }
        }

        public bool Contains(int prime)
        {
            return _primes.Contains(prime);
        }

        public bool TryAdd(int prime)
        {
            if (!PrimeMath.IsPrime(prime) || _primes.Count >= _capacity || _primes.Contains(prime))
            {
                return false;
            }

            _primes.Add(prime);
            _primes.Sort();
            return true;
        }
    }
}
