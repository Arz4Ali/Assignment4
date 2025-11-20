namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Object 1
            Student s1 = new Student();
            s1.rollNo = 1;
            s1.name = "Arz";
            s1.age = 20;

            // Object 2
            Student s2 = new Student();
            s2.rollNo = 2;
            s2.name = "Vai";
            s2.age = 21;

            // Display object 1
            Console.WriteLine("Student 1:");
            Console.WriteLine("Roll No: " + s1.rollNo);
            Console.WriteLine("Name: " + s1.name);
            Console.WriteLine("Age: " + s1.age);

            // Display object 2
            Console.WriteLine("\nStudent 2:");
            Console.WriteLine("Roll No: " + s2.rollNo);
            Console.WriteLine("Name: " + s2.name);
            Console.WriteLine("Age: " + s2.age);

            // Print static field
            Console.WriteLine("\nclgname: " + Student.clgname);
        }
    }
}
