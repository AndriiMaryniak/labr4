using System;
using System.Globalization;

namespace IntervalFinderApp
{
    class Program
    {
        public static double f(double x)
        {
            return x * x - 4;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Пошук інтервалу локалізації кореня для x^2 - 4 = 0 ");

            Console.Write("Введіть початкову точку пошуку (наприклад, 0): ");
            double startX = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Введіть крок табулювання (наприклад, 0.5): ");
            double step = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Введіть максимальну кількість кроків (наприклад, 100): ");
            int maxSteps = Convert.ToInt32(Console.ReadLine());

            double a, b;
            bool isFound = false;

            for (int i = 0; i < maxSteps; i++)
            {
                a = startX + i * step;
                b = startX + (i + 1) * step;

                Console.WriteLine($"Перевірка інтервалу [{a:F2}; {b:F2}]... f(a)={f(a):F2}, f(b)={f(b):F2}");

                if (f(a) * f(b) < 0)
                {
                    Console.WriteLine($"\nЗнайдено інтервал локалізації кореня: [{a}, {b}]");
                    isFound = true;
                    break;
                }

                if (Math.Abs(f(a)) < 1e-9)
                {
                    Console.WriteLine($"\nКорінь знаходиться в точці a = {a}");
                    isFound = true;
                    break;
                }
            }

            if (!isFound)
            {
                Console.WriteLine("\nІнтервал не знайдено за вказану кількість кроків.");
            }

            Console.ReadLine();
        }
    }
}