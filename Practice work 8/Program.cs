using System;

namespace DelegatesAllInOne
{
    // Делегат для функцій виду double -> double (Задача 1)
    delegate double Function(double x);

    // Делегат без параметрів для виводу дня та розкладу (Задача 2)
    delegate void DayInfo();

    // Універсальний делегат (Задача 3)
    delegate T DoMath<T>(T a, T b);

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ ДЕЛЕГАТІВ ===");
                Console.WriteLine("1 - Просте використання делегатів (F(x))");
                Console.WriteLine("2 - Групове перетворення методів (дні тижня)");
                Console.WriteLine("3 - Універсальні делегати (калькулятор)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunTask1();
                        break;
                    case "2":
                        RunTask2();
                        break;
                    case "3":
                        RunTask3();
                        break;
                    case "0":
                        return; // вихід з програми
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ================== ЗАДАЧА 1 ==================
        // Просте використання делегатів: F(x)
        static void RunTask1()
        {
            Console.Clear();
            Console.WriteLine("Задача 1. Обчислення F(x) за допомогою делегата.");
            Console.WriteLine("F(x) = sin(2x), якщо x > 0");
            Console.WriteLine("F(x) = 1 - 2*sin(2x), якщо x <= 0");
            Console.WriteLine();

            Console.Write("Введіть значення x: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Потрібно було ввести число");
                Pause();
                return;
            }

            if (!double.TryParse(input, out double x))
            {
                Console.WriteLine("Помилка: введене значення не є числом.");
                Pause();
                return;
            }

            Function f;

            if (x > 0)
            {
                f = PositiveFunction;      // групове перетворення методу
            }
            else
            {
                f = NonPositiveFunction;
            }

            double result = f(x);
            Console.WriteLine($"F({x}) = {result}");

            Pause();
        }

        static double PositiveFunction(double x)
        {
            return Math.Sin(2 * x);
        }

        static double NonPositiveFunction(double x)
        {
            return 1 - 2 * Math.Sin(2 * x);
        }

        // ================== ЗАДАЧА 2 ==================
        // Групове перетворення методів: дні тижня
        static void RunTask2()
        {
            Console.Clear();
            Console.WriteLine("Задача 2. День тижня та розклад за допомогою делегата.");
            Console.Write("Введіть номер дня тижня (1-7): ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int dayNumber))
            {
                Console.WriteLine("Помилка: потрібно ввести ціле число від 1 до 7.");
                Pause();
                return;
            }

            DayInfo dayDelegate;

            switch (dayNumber)
            {
                case 1:
                    dayDelegate = Monday;
                    break;
                case 2:
                    dayDelegate = Tuesday;
                    break;
                case 3:
                    dayDelegate = Wednesday;
                    break;
                case 4:
                    dayDelegate = Thursday;
                    break;
                case 5:
                    dayDelegate = Friday;
                    break;
                case 6:
                    dayDelegate = Saturday;
                    break;
                case 7:
                    dayDelegate = Sunday;
                    break;
                default:
                    Console.WriteLine("Номер дня має бути від 1 до 7.");
                    Pause();
                    return;
            }

            dayDelegate();

            Pause();
        }

        static void Monday()
        {
            Console.WriteLine("Понеділок");
            Console.WriteLine("Розклад: ООП, Математика, Англійська.");
        }

        static void Tuesday()
        {
            Console.WriteLine("Вівторок");
            Console.WriteLine("Розклад: Алгоритми, Фізика, Історія.");
        }

        static void Wednesday()
        {
            Console.WriteLine("Середа");
            Console.WriteLine("Розклад: Бази даних, ООП, Соціологія.");
        }

        static void Thursday()
        {
            Console.WriteLine("Четвер");
            Console.WriteLine("Розклад: Комп'ютерні мережі, Фізкультура, Філософія.");
        }

        static void Friday()
        {
            Console.WriteLine("П’ятниця");
            Console.WriteLine("Розклад: Web-програмування, Математичний аналіз, Практика.");
        }

        static void Saturday()
        {
            Console.WriteLine("Субота");
            Console.WriteLine("Розклад: Лабораторні роботи, Самостійна робота.");
        }

        static void Sunday()
        {
            Console.WriteLine("Неділя");
            Console.WriteLine("Розклад: Вихідний день :)");
        }

        // ================== ЗАДАЧА 3 ==================
        // Універсальні делегати: консольний калькулятор
        static void RunTask3()
        {
            Console.Clear();
            Console.WriteLine("Задача 3. Консольний калькулятор з універсальними делегатами.");
            Console.WriteLine("Операції: +, -, *, /");
            Console.WriteLine();

            Console.WriteLine("Оберіть тип чисел:");
            Console.WriteLine("1 - цілі (int)");
            Console.WriteLine("2 - дійсні (double)");
            Console.Write("Ваш вибір: ");

            string typeChoice = Console.ReadLine();

            Console.Write("Введіть перше число: ");
            string sA = Console.ReadLine();
            Console.Write("Введіть друге число: ");
            string sB = Console.ReadLine();

            Console.Write("Введіть операцію (+, -, *, /): ");
            string op = Console.ReadLine();

            if (typeChoice == "1")
            {
                if (!int.TryParse(sA, out int a) || !int.TryParse(sB, out int b))
                {
                    Console.WriteLine("Помилка: потрібно було ввести цілі числа.");
                    Pause();
                    return;
                }

                DoMath<int> operation = GetIntOperation(op);
                if (operation == null)
                {
                    Console.WriteLine("Невідома операція.");
                    Pause();
                    return;
                }

                if (op == "/" && b == 0)
                {
                    Console.WriteLine("Помилка: ділення на нуль.");
                    Pause();
                    return;
                }

                int result = operation(a, b);
                Console.WriteLine($"Результат: {result}");
            }
            else if (typeChoice == "2")
            {
                if (!double.TryParse(sA, out double a) || !double.TryParse(sB, out double b))
                {
                    Console.WriteLine("Помилка: потрібно було ввести дійсні числа.");
                    Pause();
                    return;
                }

                DoMath<double> operation = GetDoubleOperation(op);
                if (operation == null)
                {
                    Console.WriteLine("Невідома операція.");
                    Pause();
                    return;
                }

                if (op == "/" && Math.Abs(b) < double.Epsilon)
                {
                    Console.WriteLine("Помилка: ділення на нуль.");
                    Pause();
                    return;
                }

                double result = operation(a, b);
                Console.WriteLine($"Результат: {result}");
            }
            else
            {
                Console.WriteLine("Невірний вибір типу.");
            }

            Pause();
        }

        // Вибір операції для int
        static DoMath<int> GetIntOperation(string op)
        {
            return op switch
            {
                "+" => Add,
                "-" => Subtract,
                "*" => Multiply,
                "/" => Divide,
                _ => null
            };
        }

        // Вибір операції для double
        static DoMath<double> GetDoubleOperation(string op)
        {
            return op switch
            {
                "+" => Add,
                "-" => Subtract,
                "*" => Multiply,
                "/" => Divide,
                _ => null
            };
        }

        // Методи для int
        static int Add(int a, int b) => a + b;
        static int Subtract(int a, int b) => a - b;
        static int Multiply(int a, int b) => a * b;
        static int Divide(int a, int b) => a / b;

        // Перевантажені методи для double
        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;
        static double Divide(double a, double b) => a / b;

        // ================== СЕРВІСНИЙ МЕТОД ==================
        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey();
        }
    }
}

