namespace task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
              ParameterDemo demo = new ParameterDemo();
                // Using ref parameter
                int num = 5;
                demo.increase(ref num);
                Console.WriteLine("After increase: " + num);

                //Fullname
                demo.GetFullName(out string fullname);
                Console.WriteLine("Full Name: " + fullname);

                // sum of sabai hai
                int sum = demo.SumAll(1, 2, 3, 4, 5);
                Console.WriteLine("Sum: " + sum);
        }
        }
    }

