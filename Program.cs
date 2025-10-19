using System;

namespace CombinedSolverApp
{
    class Program
    {
        public static double f(double x)
        {
            return x * x - 4;
        }

        public static double fp(double x)
        {
            return 2 * x;
        }

        public static double f2p(double x)
        {
            return 2;
        }

        public static void BisectionMethod(double a, double b, double eps)
        {
            if (f(a) * f(b) > 0)
            {
                Console.WriteLine("\nНа цьому інтервалі кореня немає або їх парна кількість.");
                return;
            }

            double c = 0;
            int iterations = 0;

            while (Math.Abs(b - a) > eps)
            {
                c = (a + b) / 2;
                iterations++;
                if (Math.Abs(f(c)) < eps) break;
                else if (f(a) * f(c) < 0) b = c;
                else a = c;
            }

            double root = (a + b) / 2;
            Console.WriteLine($"\nРезультат (МДН): x = {root}, знайдено за {iterations} ітерацій.");
        }

        public static void NewtonMethod(double a, double b, double eps)
        {
            Console.WriteLine("Введіть максимальну кількість ітерацій (Kmax):");
            int kmax = Convert.ToInt32(Console.ReadLine());
            double x;

            if (f(b) * f2p(b) > 0) x = b;
            else if (f(a) * f2p(a) > 0) x = a;
            else
            {
                Console.WriteLine("\nДля цього інтервалу збіжність методу Ньютона не гарантується.");
                return;
            }

            for (int i = 1; i <= kmax; i++)
            {
                double dx = f(x) / fp(x);
                x -= dx;
                if (Math.Abs(dx) < eps)
                {
                    Console.WriteLine($"\nРезультат (МН): x = {x}, знайдено за {i} ітерацій.");
                    return;
                }
            }

            Console.WriteLine($"\nКорінь не знайдено за {kmax} ітерацій.");
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n Головне меню ");
                Console.WriteLine("Оберіть метод для розв'язання рівняння x^2 - 4 = 0:");
                Console.WriteLine("1. Метод ділення навпіл (МДН)");
                Console.WriteLine("2. Метод Ньютона (МН)");
                Console.WriteLine("3. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                if (choice == "3")
                {
                    break;
                }

                if (choice != "1" && choice != "2")
                {
                    Console.WriteLine("Неправильний вибір. Спробуйте ще раз.");
                    continue;
                }

                Console.WriteLine("\nВведіть спільні вхідні дані:");
                Console.Write("Початкова межа інтервалу a: ");
                double a = Convert.ToDouble(Console.ReadLine());

                Console.Write("Кінцева межа інтервалу b: ");
                double b = Convert.ToDouble(Console.ReadLine());

                Console.Write("Бажана точність Eps: ");
                double eps = Convert.ToDouble(Console.ReadLine());

                switch (choice)
                {
                    case "1":
                        BisectionMethod(a, b, eps);
                        break;
                    case "2":
                        NewtonMethod(a, b, eps);
                        break;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
                Console.ReadKey();
            }
        }
    }
}