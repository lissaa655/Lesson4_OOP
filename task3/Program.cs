using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace FunnyDecoder
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Жартівлива програма «Дешифратор»");
            Console.WriteLine("Прийменники будуть замінені словом ГАВ!");

            Console.Write("Введіть назву файлу: ");
            string fileName = Console.ReadLine();

            try
            {
                string text = File.ReadAllText(fileName, Encoding.UTF8);

                string prepositionsPattern = @"\b(в|у|на|до|з|із|зі|за|під|над|перед|через|біля|для|без|про|при|по|від|між|серед|після|коло)\b";

                string result = Regex.Replace(
                    text,
                    prepositionsPattern,
                    "ГАВ!",
                    RegexOptions.IgnoreCase
                );

                File.WriteAllText("result.txt", result, Encoding.UTF8);

                Console.WriteLine("Готово! Результат збережено у файл result.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}