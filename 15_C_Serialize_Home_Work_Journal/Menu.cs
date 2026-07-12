using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace _15_C_Serialize_Home_Work_Journal
{
    public class Menu
    {
        private Journal journal = new Journal();
        private const string fname = "journal.json";

        public void Run()
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;

            while (true)
            {
                Console.WriteLine("\n1. Ввести інформацію ");
                Console.WriteLine("2. Вивести інформацію ");
                Console.WriteLine("3. Серіалізувати у файл ");
                Console.WriteLine("4. Завантажити з файлу ");
                Console.WriteLine("0. Вихід ");
                Console.Write("Ваш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        journal.Input();
                        break;
                    case "2":
                        Console.WriteLine(journal); 
                        break;
                    case "3":
                        File.WriteAllText(fname, JsonSerializer.Serialize(journal));
                        Console.WriteLine("Журнал збережено у файл");
                        break;
                    case "4":
                        if (File.Exists(fname))
                        {
                            journal = JsonSerializer.Deserialize<Journal>(File.ReadAllText(fname))!;
                            Console.WriteLine($"Журнал завантажено з файлу:\n{journal}");
                        }
                        else Console.WriteLine("Файл не знайдено");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір");
                        break;
                }
            }

        }
    }
}
