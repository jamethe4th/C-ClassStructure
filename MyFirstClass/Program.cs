namespace MyFirstClass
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

 
            













 internal class Program
 {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
 }
}
