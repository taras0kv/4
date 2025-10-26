using System;

namespace lab_4_dod
{
    class Program
    {
        // Приклади функцій — можеш додати свої
        static double F1(double x) => Math.Pow(x, 3) - 2 * x - 5;           // x^3 - 2x - 5
        static double DF1(double x) => 3 * x * x - 2;                       // похідна

        static double F2(double x) => Math.Cos(x) - x;                      // cos(x) - x
        static double DF2(double x) => -Math.Sin(x) - 1;

        static double F3(double x) => x * x - 2;                            // x^2 - 2
        static double DF3(double x) => 2 * x;

        // Метод ділення навпіл (bisection)
        // Параметри: f - функція, a,b - початковий інтервал (a<b і f(a)*f(b)<0), tol - точність, maxIter - макс. ітерацій
        static (double root, int iterations, bool success) Bisection(Func<double, double> f, double a, double b, double tol = 1e-8, int maxIter = 100)
        {
            double fa = f(a), fb = f(b);
            if (fa == 0.0) return (a, 0, true);
            if (fb == 0.0) return (b, 0, true);
            if (fa * fb > 0) return (double.NaN, 0, false); // інтервал не містить кореня

            double mid = a;
            int iter = 0;
            while (iter < maxIter)
            {
                mid = 0.5 * (a + b);
                double fm = f(mid);

                if (Math.Abs(fm) <= tol || (b - a) / 2.0 <= tol)
                    return (mid, iter + 1, true);

                iter++;

                if (fa * fm < 0)
                {
                    b = mid;
                    fb = fm;
                }
                else
                {
                    a = mid;
                    fa = fm;
                }
            }
            return (mid, iter, false);
        }

        // Метод Ньютона
        // Параметри: f, df - похідна, x0 - початкове наближення, tol, maxIter
        static (double root, int iterations, bool success) Newton(Func<double, double> f, Func<double, double> df, double x0, double tol = 1e-8, int maxIter = 100)
        {
            double x = x0;
            int iter = 0;
            while (iter < maxIter)
            {
                double fx = f(x);
                double dfx = df(x);

                if (Math.Abs(fx) <= tol)
                    return (x, iter, true);

                if (Math.Abs(dfx) < 1e-14) // уникати ділення на нуль
                    return (x, iter, false);

                double xNext = x - fx / dfx;

                if (Math.Abs(xNext - x) <= tol)
                    return (xNext, iter + 1, true);

                x = xNext;
                iter++;
            }
            return (x, iter, false);
        }

        // Пошук інтервалу локалізації кореня шляхом табулювання:
        // обходить [start, end] з кроком step і шукає перший інтервал [x, x+step] з різними знаками f
        static (double a, double b, bool found) FindBracket(Func<double, double> f, double start, double end, double step)
        {
            if (step <= 0) throw new ArgumentException("Step must be > 0");
            double x = start;
            double fx = f(x);
            while (x + step <= end + 1e-12)
            {
                double xNext = x + step;
                double fxNext = f(xNext);

                if (double.IsNaN(fx) || double.IsNaN(fxNext))
                    return (double.NaN, double.NaN, false);

                if (fx == 0.0) return (x, x, true);
                if (fxNext == 0.0) return (xNext, xNext, true);

                if (fx * fxNext < 0.0)
                    return (x, xNext, true);

                x = xNext;
                fx = fxNext;
            }
            return (double.NaN, double.NaN, false);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Розв'язок нелінійних рівнянь: МДН (ділення навпіл) та МН (Ньютона) ===\n");

            // Демонстрація форматованого виведення (як у твоєму прикладі)
            double d = 3.1415926;
            Console.WriteLine("Приклад форматованого виведення:");
            Console.WriteLine("{0}", d);           // загальний
            Console.WriteLine("{0:F2}", d);       // 2 знаки
            Console.WriteLine(string.Format("{0:F3}", d)); // 3 знаки
            Console.WriteLine(d.ToString("F2"));
            Console.WriteLine(d.ToString("E"));
            Console.WriteLine(d.ToString("G"));
            Console.WriteLine();

            // Вибір користувача: функція
            Console.WriteLine("Оберіть функцію для вирішення:");
            Console.WriteLine("1) f(x) = x^3 - 2x - 5");
            Console.WriteLine("2) f(x) = cos(x) - x");
            Console.WriteLine("3) f(x) = x^2 - 2");
            Console.Write("Введіть номер (1-3): ");
            string choice = Console.ReadLine();
            Func<double, double> f;
            Func<double, double> df;
            switch (choice)
            {
                case "1": f = F1; df = DF1; break;
                case "2": f = F2; df = DF2; break;
                case "3": f = F3; df = DF3; break;
                default:
                    Console.WriteLine("Невірний вибір. За замовчуванням вибрано варіант 1.");
                    f = F1; df = DF1; break;
            }

            // Загальні параметри
            Console.Write("Введіть точність tol (наприклад 1e-8): ");
            double tol = 1e-8;
            if (!double.TryParse(Console.ReadLine(), out tol)) tol = 1e-8;

            Console.Write("Введіть макс. кількість ітерацій (наприклад 100): ");
            int maxIter = 100;
            if (!int.TryParse(Console.ReadLine(), out maxIter)) maxIter = 100;

            Console.WriteLine("\nОберіть метод розв'язування:");
            Console.WriteLine("1) МДН (метод ділення навпіл / bisection)");
            Console.WriteLine("2) МН (метод Ньютона)");
            Console.Write("Введіть 1 або 2: ");
            string method = Console.ReadLine();

            if (method == "1")
            {
                Console.WriteLine("\nВи обрали МДН (bisection).");
                Console.Write("Чи бажаєте, щоб програма знайшла інтервал автоматично (tabulation)? (y/n): ");
                string autoBracket = Console.ReadLine()?.ToLower();

                double a = 0, b = 0;
                bool found = false;

                if (autoBracket == "y" || autoBracket == "yes")
                {
                    Console.Write("Введіть початкову точку пошуку start: ");
                    double start = double.TryParse(Console.ReadLine(), out start) ? start : -10.0;
                    Console.Write("Введіть кінцеву точку пошуку end: ");
                    double end = double.TryParse(Console.ReadLine(), out end) ? end : 10.0;
                    Console.Write("Введіть крок табулювання step (наприклад 0.1): ");
                    double step = double.TryParse(Console.ReadLine(), out step) ? step : 0.1;

                    var bracket = FindBracket(f, start, end, step);
                    if (bracket.found)
                    {
                        a = bracket.a; b = bracket.b; found = true;
                        Console.WriteLine($"Знайдено інтервал локалізації: a = {a:F6}, b = {b:F6}");
                    }
                    else
                    {
                        Console.WriteLine("Не знайдено інтервал локалізації на вказаному відрізку.");
                    }
                }
                else
                {
                    Console.Write("Введіть ліву межу a: ");
                    a = double.TryParse(Console.ReadLine(), out a) ? a : double.NaN;
                    Console.Write("Введіть праву межу b: ");
                    b = double.TryParse(Console.ReadLine(), out b) ? b : double.NaN;
                    found = !double.IsNaN(a) && !double.IsNaN(b);
                }

                if (!found)
                {
                    Console.WriteLine("Неможливо продовжити без інтервалу локалізації. Завершення.");
                }
                else
                {
                    var result = Bisection(f, a, b, tol, maxIter);
                    if (result.success)
                    {
                        Console.WriteLine($"\nКорінь (МДН): x = {result.root.ToString("F10")}");
                        Console.WriteLine($"f(x) = {f(result.root).ToString("E6")}");
                        Console.WriteLine($"Ітерацій виконано: {result.iterations}");
                    }
                    else
                    {
                        Console.WriteLine("\nМДН не досягнув заданої точності або виникла помилка в методі.");
                        Console.WriteLine($"Останнє наближення: x = {result.root}, ітерацій: {result.iterations}");
                    }
                }
            }
            else // Newton
            {
                Console.WriteLine("\nВи обрали МН (метод Ньютона).");
                Console.Write("Введіть початкове наближення x0: ");
                double x0 = double.TryParse(Console.ReadLine(), out x0) ? x0 : 1.0;

                var result = Newton(f, df, x0, tol, maxIter);
                if (result.success)
                {
                    Console.WriteLine($"\nКорінь (Ньютона): x = {result.root.ToString("F10")}");
                    Console.WriteLine($"f(x) = {f(result.root).ToString("E6")}");
                    Console.WriteLine($"Ітерацій виконано: {result.iterations}");
                }
                else
                {
                    Console.WriteLine("\nМетод Ньютона не збігся або похідна занадто мала.");
                    Console.WriteLine($"Останнє наближення: x = {result.root}, ітерацій: {result.iterations}");
                }
            }

            Console.WriteLine("\nНатисніть Enter для виходу...");
            Console.ReadLine();
        }
    }

}
