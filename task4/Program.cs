using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string fileName = "check.txt";

            // Створюємо файл-чек
            string[] checkData =
            {
                "05.07.2026",
                "Хліб;45.50",
                "Молоко;38.90",
                "Сир;120.75",
                "Сік;65.20",
                "Шоколад;54.30"
            };

            File.WriteAllLines(fileName, checkData, Encoding.UTF8);

            string[] lines = File.ReadAllLines(fileName, Encoding.UTF8);

            DateTime date = DateTime.ParseExact(
                lines[0],
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture
            );

            CultureInfo currentCulture = CultureInfo.CurrentCulture;
            CultureInfo usCulture = new CultureInfo("en-US");

            Console.WriteLine("=== Поточна локаль користувача ===");
            PrintCheck(lines, date, currentCulture, "Дата покупки", "Разом");

            Console.WriteLine();
            Console.WriteLine("=== Локаль en-US ===");
            PrintCheck(lines, date, usCulture, "Purchase date", "Total");

            Console.ReadKey();
        }

        static void PrintCheck(
            string[] lines,
            DateTime date,
            CultureInfo culture,
            string dateText,
            string totalText)
        {
            decimal total = 0;

            Console.WriteLine($"{dateText}: {date.ToString("D", culture)}");
            Console.WriteLine();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');

                string productName = parts[0];
                decimal price = decimal.Parse(parts[1], CultureInfo.InvariantCulture);

                total += price;

                Console.WriteLine($"{productName,-15} - {price.ToString("C", culture)}");
            }

            Console.WriteLine("-----------------------------");
            Console.WriteLine($"{totalText}: {total.ToString("C", culture)}");
        }
    }
}
