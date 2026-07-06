using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace WebPageParser
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введіть адресу web-сторінки: ");
            string url = Console.ReadLine();

            try
            {
                WebClient client = new WebClient();
                client.Encoding = Encoding.UTF8;

                string html = client.DownloadString(url);

                string linkPattern = @"https?://[^\s""'<>]+";
                string emailPattern = @"[\w\.-]+@[\w\.-]+\.\w+";
                string phonePattern = @"(\+?\d{1,3}[\s\-]?)?(\(?\d{2,4}\)?[\s\-]?)?\d{3}[\s\-]?\d{2,4}[\s\-]?\d{2,4}";

                MatchCollection links = Regex.Matches(html, linkPattern);
                MatchCollection emails = Regex.Matches(html, emailPattern);
                MatchCollection phones = Regex.Matches(html, phonePattern);

                using (StreamWriter writer = new StreamWriter("result.txt", false, Encoding.UTF8))
                {
                    writer.WriteLine("ПОСИЛАННЯ:");
                    foreach (Match link in links)
                    {
                        writer.WriteLine(link.Value);
                    }

                    writer.WriteLine();
                    writer.WriteLine("EMAIL-АДРЕСИ:");
                    foreach (Match email in emails)
                    {
                        writer.WriteLine(email.Value);
                    }

                    writer.WriteLine();
                    writer.WriteLine("НОМЕРИ ТЕЛЕФОНІВ:");
                    foreach (Match phone in phones)
                    {
                        writer.WriteLine(phone.Value);
                    }
                }

                Console.WriteLine("Дані успішно збережено у файл result.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}