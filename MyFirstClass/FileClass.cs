using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstClass
{
    internal class FileClass
    {
        public class MyClass
        {
            string name;
            int age;
            public string Name { get; set; }
            public int Age { get; set; }
            public MyClass(string name, int age)
            {
                Name = name;
                Age = age;
            }

            public void DisplayInfo()
            {
                Console.WriteLine($"Name: {Name}, age: {Age}");
            }
        }
    }
}
