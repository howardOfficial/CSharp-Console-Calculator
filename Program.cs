using System;

namespace ConsoleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Простой калькулятор ===");
            Console.WriteLine("Введите первое число:");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите операцию (+, -, *, /):");
            string op = Console.ReadLine();

            Console.WriteLine("Введите второе число:");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;
            bool error = false;

            // Выполняем операцию в зависимости от введенного символа
            switch (op)
            {
                case "+": result = num1 + num2; break;
                case "-": result = num1 - num2; break;
                case "*": result = num1 * num2; break;
                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Ошибка: Деление на ноль!");
                        error = true;
                    }
                    else
                    {
                        result = num1 / num2;
                    }
                    break;
                default:
                    Console.WriteLine("Ошибка: Неизвестная операция.");
                    error = true;
                    break;
            }

            // Выводим результат, если не было ошибок
            if (!error)
            {
                Console.WriteLine($"Результат: {num1} {op} {num2} = {result}");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
