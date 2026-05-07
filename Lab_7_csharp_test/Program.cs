using System;
using Lab_7_csharp_lib;

namespace Lab_7_csharp_test
{
    class Program
    {
        static void Main(string[] args)
        {
            Expression[] expressions = new Expression[]
            {
                new Expression(2, 3, 5, 1),
                new Expression(4, 2, 1, 10),
                new Expression(1, 1, -50, 0)
            };

            foreach (var expr in expressions)
            {
                try
                {
                    double result = expr.Calculate();
                    Console.WriteLine($"Результат: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Виняток: " + ex.Message);
                }
            }
        }
    }
}
