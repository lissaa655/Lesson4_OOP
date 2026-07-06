using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Registration
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Реєстрація користувача ===");

            Console.Write("Введіть логін: ");
            string login = Console.ReadLine();

            Console.Write("Введіть пароль: ");
            string password = Console.ReadLine();

            string loginPattern = @"^[A-Za-z]+$";
            string passwordPattern = @"^[A-Za-z0-9!@#$%^&*()_+\-=\[\]{};':"",.<>/?\\|`~]+$";

            if (!Regex.IsMatch(login, loginPattern))
            {
                Console.WriteLine("Помилка! Логін повинен містити тільки латинські літери.");
            }
            else if (!Regex.IsMatch(password, passwordPattern))
            {
                Console.WriteLine("Помилка! Пароль містить недопустимі символи.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Реєстрація успішна!");
                Console.WriteLine($"Логін: {login}");
                Console.WriteLine($"Пароль: {password}");
            }

            Console.ReadKey();
        }
    }
}