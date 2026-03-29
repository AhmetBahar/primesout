namespace PrimeOut.Core
{
    public static class PrimeMath
    {
        public static bool IsPrime(int value)
        {
            if (value < 2)
            {
                return false;
            }

            if (value == 2)
            {
                return true;
            }

            if (value % 2 == 0)
            {
                return false;
            }

            for (int divisor = 3; divisor * divisor <= value; divisor += 2)
            {
                if (value % divisor == 0)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool TryDivide(int value, int divisor, out int reducedValue)
        {
            reducedValue = value;
            if (divisor < 2 || value < 2 || value % divisor != 0)
            {
                return false;
            }

            reducedValue = value / divisor;
            return true;
        }
    }
}
