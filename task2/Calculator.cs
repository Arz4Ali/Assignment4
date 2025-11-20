using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    internal class Calculator
    {
        public void PrintWelcome()
        {
                       Console.WriteLine("Welcome to the Calculator!");
        }
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Multiply(int a, int b=1)
        {
            return a * b;
        }
    }
}
