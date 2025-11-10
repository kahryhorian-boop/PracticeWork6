using System;
using System.Collections;
using System.Collections.Generic;

namespace PracticeWork5.Task2
{
    // ======= ІНТЕРФЕЙС =======
    public interface IDocument
    {
        string Author { get; set; }
        DateTime Date { get; set; }

        string Get_Requisites();
        double Get_Cost();
    }

    // ======= БАЗОВИЙ КЛАС =======
    public abstract class Document : IDocument, IComparable<Document>
    {
        public string Author { get; set; }
        public DateTime Date { get; set; }
        public int PageCount { get; set; }
        public int SecrecyLevel { get; set; }

        protected Document(string author, DateTime date, int pages, int secrecy)
        {
            Author = author;
            Date = date;
            PageCount = pages;
            SecrecyLevel = secrecy;
        }

        public abstract string Get_Requisites();
        public abstract double Get_Cost();

        // --- IComparable: порівняння за кількістю сторінок ---
        public int CompareTo(Document? other)
        {
            if (other == null) return 1;
            return PageCount.CompareTo(other.PageCount);
        }

        public override string ToString()
        {
            string secrecyName = SecrecyLevel switch
            {
                1 => "Цілком таємно",
                2 => "Таємно",
                3 => "Для службового використання",
                4 => "Для загального доступу",
                _ => "Невідомо"
            };

            return $"{GetType().Name,-10} | Автор: {Author,-15} | Стор.: {PageCount,2} | Таємність: {secrecyName}";
        }
    }

    // ======= КВИТАНЦІЯ =======
    public class Receipt : Document
    {
        public string Payer { get; set; }
        public string Receiver { get; set; }
        public double Amount { get; set; }

        public Receipt(string author, DateTime date, int pages, int secrecy, string payer, string receiver, double amount)
            : base(author, date, pages, secrecy)
        {
            Payer = payer;
            Receiver = receiver;
            Amount = amount;
        }

        public override string Get_Requisites()
        {
            return $"Квитанція від {Date.ToShortDateString()}, Платник: {Payer}, Одержувач: {Receiver}";
        }

        public override double Get_Cost() => Amount;
    }

    // ======= НАКЛАДНА =======
    public class Invoice : Document
    {
        public string Supplier { get; set; }
        public string Buyer { get; set; }
        public double Total { get; set; }

        public Invoice(string author, DateTime date, int pages, int secrecy, string supplier, string buyer, double total)
            : base(author, date, pages, secrecy)
        {
            Supplier = supplier;
            Buyer = buyer;
            Total = total;
        }

        public override string Get_Requisites()
        {
            return $"Накладна від {Date.ToShortDateString()}, Постачальник: {Supplier}, Покупець: {Buyer}";
        }

        public override double Get_Cost() => Total;
    }

    // ======= КОМПАРАТОР =======
    public class DocumentComparer : IComparer<Document>
    {
        public int Compare(Document? x, Document? y)
        {
            if (x == null || y == null) return 0;

            // Спочатку порівнюємо за сторінками
            int result = x.PageCount.CompareTo(y.PageCount);
            if (result == 0)
            {
                // Якщо рівні — порівнюємо за таємністю
                result = x.SecrecyLevel.CompareTo(y.SecrecyLevel);
            }
            return result;
        }
    }

    // ======= КОЛЕКЦІЯ ДОКУМЕНТІВ =======
    public class DocumentCollection : IEnumerable<Document>
    {
        private List<Document> documents = new();

        public void Add(Document doc) => documents.Add(doc);

        public IEnumerator<Document> GetEnumerator() => documents.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void Sort() => documents.Sort();
        public void Sort(IComparer<Document> comparer) => documents.Sort(comparer);
    }

    // ======= MAIN =======
    class Program
    {
        static void Main(string[] args)
        {
            var docs = new DocumentCollection();

            docs.Add(new Receipt("Іваненко І.І.", DateTime.Now, 2, 4, "Петренко", "ТОВ 'Енерго'", 1500));
            docs.Add(new Invoice("Сидоренко С.С.", DateTime.Now, 10, 2, "ТОВ 'БудСервіс'", "ТОВ 'Мегабуд'", 9800));
            docs.Add(new Receipt("Павленко О.О.", DateTime.Now, 5, 3, "Коваленко", "ТОВ 'Люкс'", 3000));
            docs.Add(new Invoice("Мельник І.І.", DateTime.Now, 3, 1, "ТОВ 'ПромБуд'", "ТОВ 'ЕлітСервіс'", 4500));

            Console.WriteLine("=== Початковий список документів ===");
            foreach (var d in docs)
                Console.WriteLine(d);

            // --- Сортування за кількістю сторінок ---
            docs.Sort();
            Console.WriteLine("\n=== Сортування за кількістю сторінок ===");
            foreach (var d in docs)
                Console.WriteLine(d);

            // --- Сортування за сторінками + таємністю ---
            docs.Sort(new DocumentComparer());
            Console.WriteLine("\n=== Сортування за кількістю сторінок і рівнем таємності ===");
            foreach (var d in docs)
                Console.WriteLine(d);
        }
    }
}

