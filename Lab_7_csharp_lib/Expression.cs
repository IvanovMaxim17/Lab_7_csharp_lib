using System;

namespace Lab_7_csharp_lib
{
    public class Expression
    {
        private double a, b, c, d;

        public Expression(double a, double b, double c, double d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }

        public double A => a;
        public double B => b;
        public double C => c;
        public double D => d;

        public double Calculate()
        {
            try
            {
                double numerator = (a * b / 4 - 1);
                double denominator = MathHelper.SafeSqrt(41 - d - b * a + c);

                if (denominator == 0)
                    throw new DivideByZeroException();

                return numerator / denominator;
            }
            catch (ArgumentException ex)
            {
                throw new Exception("Помилка при обчисленні виразу: " + ex.Message);
            }
            catch (DivideByZeroException)
            {
                throw new Exception("Ділення на нуль у виразі!");
            }
        }
    }
}
