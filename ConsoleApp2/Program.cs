using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число для форматирования: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out double number))
            {
                string formatted = Ec.Format(number);
                Console.WriteLine($"Результат: {formatted}");
            }
            else
            {
                Console.WriteLine("Ошибка: введено не число!");
            }

            Console.WriteLine("\nЗапуск теста...");
            RunFormatTest();
            Console.ReadLine();
        }
        static void RunFormatTest()
        {
            string result = Ec.Format(4.123);
            string expected = "4.12";

            Console.WriteLine($"Тест: Format(4.123)");
            Console.WriteLine($"Ожидаем: {expected}");
            Console.WriteLine($"Получили: {result}");
            Console.WriteLine($"Тест {(result == expected ? "пройден" : "провален")}");
        }

    }
}

