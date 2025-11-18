using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating two objects
            Student s1 = new Student();
            Student s2 = new Student();

            // Assigning values to instance fields
            s1.name = "Iraj Nepali";
            s1.age = 22;
            s1.address = "Biratnagar";

            s2.name = "Hridaya Magar";
            s2.age = 22;
            s2.address = "Damak";

            // Displaying values of object 1
            Console.WriteLine("---- Student 1 ----");
            Console.WriteLine("Name: " + s1.name);
            Console.WriteLine("Age: " + s1.age);
            Console.WriteLine("Address: " + s1.address);

            // Displaying values of object 2
            Console.WriteLine("\n---- Student 2 ----");
            Console.WriteLine("Name: " + s2.name);
            Console.WriteLine("Age: " + s2.age);
            Console.WriteLine("Address: " + s2.address);

            // Display static field
            Console.WriteLine("\nCollege Name : " + Student.collegeName); //static field
        }
    }
}
