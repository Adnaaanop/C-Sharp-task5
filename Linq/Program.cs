namespace Linq
{
    public class Person
    {
        public string name { get; set; }
        public int age { get; set; }
        public string place { get; set; }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            { 
                new Person{name="Adnan",age=12,place="kozhikode"},
                new Person{name="Ashfaque",age=16,place="kozhikode"},
                new Person{name="Shameela",age=18,place="kozhikode"},
                new Person{name="Samadev",age=11,place="malappuram"},
                new Person{name="Ajay",age=17,place="malappuram"},
                new Person{name="Akshay",age=20,place="malappuram"},

            };
            var filterPeople = people
                .Where(p => p.age > 15 && p.place == "kozhikode")
                .Select(p => new { p.name, p.age });
            Console.WriteLine("People above 15 and in kozhikode");
            foreach (var peoples in filterPeople)
            {
                Console.WriteLine($"Name: {peoples.name} - Age: {peoples.age} ");
            }

            //var oldAgeMalappuram = people
            //    .Where(p => p.place == "malappuram")
            //    .OrderBy(p => p.age)
            //    //.Skip(1)
            //    .First();
            //Console.WriteLine($"Oldest people in Malappuram: {oldAgeMalappuram.name} ");

        }
    }
}
