using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    class Program
    {
        static void Main(string[] args)
        {
            Person person1 = new Person("Алексей", 30);
            Person person2 = new Person("Мария", 25);

            Console.WriteLine("Исходные данные:");
            Console.WriteLine($"Name: {person1.Name}, Age: {person1.Age}");
            Console.WriteLine($"Name: {person2.Name}, Age: {person2.Age}");
            Console.WriteLine("Попытка сброса без ref");
            ResetPersonWithoutRef(person1);
            if (person1 != null)
                Console.WriteLine($"person1 не null: Name: {person1.Name}, Age: {person1.Age}");
            Console.WriteLine("Попытка сброса с ref");
            ResetPersonWithRef(ref person2);
            if (person2 == null)
                Console.WriteLine("person2 is null: Name: null, Age: null");
            else
                Console.WriteLine($"Name: {person2.Name}, Age: {person2.Age}");

            Console.WriteLine("Изменение состояния объекта");
            person1.Name = "Петр";
            Console.WriteLine($"Name: {person1.Name}, Age: {person1.Age}");
            Console.ReadKey();

        }

        public static void ResetPersonWithoutRef(Person person)
        {
            person = null;
            Console.WriteLine("Внутри ResetPersonWithoutRef: person установлен в null");
        }

        public static void ResetPersonWithRef(ref Person person)
        {
            person = null;
            Console.WriteLine("Внутри ResetPersonWithRef: person установлен в null");
        }
    }

    class Person
    {
        public string Name;
        public int Age;
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
