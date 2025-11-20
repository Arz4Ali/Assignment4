namespace task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter marks: ");
            bool isMarksValid = int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total: ");
            bool isTotalValid = int.TryParse(Console.ReadLine(), out int total);

            if (!isMarksValid || !isTotalValid)
            {
                Console.WriteLine("Invalid input!");
                return;
            }


            double percentage = marks / total * 100; // ← WRONG on purpose

            // BREAKPOINT 2 (After calculation)

            Console.WriteLine($"Percentage: {percentage}");
        }
    }
}
