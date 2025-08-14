using System.Reflection;

namespace PrintObjectProperties
{
    using System;
    using System.Reflection;
    class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>();
            List<School> schools = new List<School>();

            Person person = new Person("John Doe", 30, "123 Main St", "johndoe@example.com");
            Person person1 = new Person("Jane Smith", 25, "789 Maple Ave", "janesmith@mail.com");
            School school = new School("Greenwood High", "A prestigious school", "456 Elm St", 1995);
            School school1 = new School("Riverdale Academy", "An elite academy", "321 Oak St", 2000);

            people.Add(person);
            people.Add(person1);
            schools.Add(school);
            schools.Add(school1);

            Console.WriteLine("People:");
            foreach (var persn in people)
            {
                Print.PrintObjectProperties(persn); Console.WriteLine();
            }

            Console.WriteLine();

            Console.WriteLine("Schools:");
            foreach (var schoool in schools)
            {
                Print.PrintObjectProperties(schoool); Console.WriteLine();
            }

        }
    }
}
