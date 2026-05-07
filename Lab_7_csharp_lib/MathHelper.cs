using System;

namespace Lab_7_csharp_lib
{
    public static class MathHelper
    {
        public static double SafeSqrt(double value)
        {
            if (value < 0)
                throw new ArgumentException("Недопустиме значення для квадратного кореня: " + value);

            return Math.Sqrt(value);
        }
    }
}
