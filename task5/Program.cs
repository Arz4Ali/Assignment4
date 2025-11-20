enum DayType
{
    Weekday,
    Weekend
}

public record Book(string title, string author, double price);

namespace task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a day: ");
            string day = Console.ReadLine().Trim().ToLower();

            DayType type;

            if (day == "friday" || day == "saturday")
            {
                type = DayType.Weekend;
            }
            else
            {
                type = DayType.Weekday;
            }

            Console.WriteLine("It is: " + type);

            Book b1 = new Book("C# Basics", "John Doe", 499.99);

            Book b2 = b1 with { title = "Advanced C#", price = 899.99 };

            Console.WriteLine("\nFirst Book:");
            Console.WriteLine(b1);

            var (title, author, price) = b2;

            Console.WriteLine("\nSecond Book (Deconstructed):");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Price: " + price);
        }
    }
}
