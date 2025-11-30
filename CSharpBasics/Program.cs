// See https://aka.ms/new-console-template for more information
using System.Diagnostics;

namespace CSharpBasics
{
    class Program : Program3
    {
        String name;
        String lastname;
        public Program(String name) //constructor
        {
            this.name = name;
        }

        public Program(String firstname, String lastname) //constructor
        {
            this.name = firstname;
            this.lastname = lastname;
        }

        public static void Main(string[] args)
        {
            Debug.WriteLine("Hello, World!");
            Program p = new Program("Krishnam");
            Program p1 = new Program("Krishnam","Madduri");
            p.getData();
            p.setData();
            p.constructData();
  
            DataTypesDemo(); // As this method is static we need to create an object to call this method

        }

        public void constructData()
        {
            Console.WriteLine($"{name} Created this method for constructor");
        }
        public void getData()
        {
            Console.WriteLine("I am in a method");
        }
       public static void DataTypesDemo()
        {
            int a = 14;
            Console.WriteLine("Number is " + a);

            String name = "Krishnam";
            Console.WriteLine("Name is " + name);
            //or
            Console.WriteLine($"Name is {name}");

            var age = 41;
            Console.WriteLine("Age is " + age);
            //age = "hello" -  we cannot pass string when the data type is var

            dynamic height = 5.7;
            Console.WriteLine($"Height is {height}");
            height = "hello"; //As he datatype is dynamic , we can pass string to the variable
            Console.WriteLine($"Height is {height}");


        }
    }
}

