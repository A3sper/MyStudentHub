using System;
using System.Numerics;

class Program
{
    const string Digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmn";

    // Перевод в десятичную систему
    static BigInteger ToDecimal(string number, int system)
    {
        BigInteger result = 0;
        bool negative = number.StartsWith("-");

        if (negative)
            number = number.Substring(1);

        if (number.Length == 0)
            throw new Exception("Число не введено");

        foreach (char symbol in number)
        {
            int digit = Digits.IndexOf(symbol);

            if (digit < 0 || digit >= system)
                throw new Exception("Недопустимая цифра");

            result = result * system + digit;
        }

        return negative ? -result : result;
    }

    // Перевод из десятичной системы
    static string FromDecimal(BigInteger number, int system)
    {
        if (number == 0)
            return "0";

        bool negative = number < 0;
        number = BigInteger.Abs(number);

        string result = "";

        while (number > 0)
        {
            int remainder = (int)(number % system);
            result = Digits[remainder] + result;
            number /= system;
        }

        return negative ? "-" + result : result;
    }

    // Ввод и проверка системы счисления
    static int ReadSystem()
    {
        Console.Write("Введите систему счисления (2-50): ");
        int system = int.Parse(Console.ReadLine());

        if (system < 2 || system > 50)
            throw new Exception("Недопустимая система счисления");

        return system;
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Перевод числа");
            Console.WriteLine("0. Выход");

            Console.Write("Выберите действие: ");
            string action = Console.ReadLine();

            if (action == "0")
                break;

            try
            {
                switch (action)
                {
                    case "1":
                    case "2":
                        {
                            int system = ReadSystem();

                            Console.Write("Первое число: ");
                            string a = Console.ReadLine();

                            Console.Write("Второе число: ");
                            string b = Console.ReadLine();

                            BigInteger x = ToDecimal(a, system);
                            BigInteger y = ToDecimal(b, system);

                            BigInteger result;

                            if (action == "1")
                                result = x + y;
                            else
                                result = x - y;

                            Console.WriteLine("Результат: " +
                                FromDecimal(result, system));

                            break;
                        }

                    case "3":
                        {
                            Console.WriteLine("Исходная система:");
                            int from = ReadSystem();

                            Console.Write("Введите число: ");
                            string number = Console.ReadLine();

                            Console.WriteLine("Конечная система:");
                            int to = ReadSystem();

                            BigInteger decimalNumber = ToDecimal(number, from);

                            Console.WriteLine("Результат: " +
                                FromDecimal(decimalNumber, to));

                            break;
                        }

                    default:
                        Console.WriteLine("Неизвестная операция");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}