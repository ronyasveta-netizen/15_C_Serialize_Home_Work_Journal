using System;
using System.Collections.Generic;
using System.Text;

namespace _15_C_Serialize_Home_Work_Journal
{
    public class Journal
    {
        public string Name { get; set; }
        public string Publisher { get; set; }
        public DateTime Date { get; set; }
        public int Pages { get; set; }

        public void Input()
        {
            Console.Write("Назва журналу: ");
            Name = Console.ReadLine() ?? "NoName";

            Console.Write("Назва видавництва: ");
            Publisher = Console.ReadLine() ?? "NoPublisher";

            Console.Write("Дата видання (рррр-мм-дд): ");
            Date = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString("yyyy-MM-dd"));

            Console.Write("Кількість сторінок: ");
            Pages = int.Parse(Console.ReadLine() ?? "0");
        }

        public override string ToString()
        {
            return $"Журнал: {Name}\nВидавництво: {Publisher}\nДата: {Date:yyyy-MM-dd}\nСторінок: {Pages}";
        }
    }
}
