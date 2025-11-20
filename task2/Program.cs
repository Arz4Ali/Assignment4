namespace task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create object
            Calculator calc = new Calculator();

            // Call methods
            calc.PrintWelcome();

            int sum = calc.Add(5, 10);
            int product = calc.Multiply(5, 10);
            int product2 = calc.Multiply(7);   // Uses default 1

            // Print results
            Console.WriteLine("Addition: " + sum);
            Console.WriteLine("Multiplication (5 * 10): " + product);
            Console.WriteLine("Multiplication (7 * default 1): " + product2);
        }
    }
}
