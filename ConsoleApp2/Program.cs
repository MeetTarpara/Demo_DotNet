// See https://aka.ms/new-console-template for more information
namespace ConsoleApp2
{
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public int Salary { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
        
            List<Employee> employees = new List<Employee>()
                {
                    new Employee { Id = 1, Name = "Meet", Department = "IT", Salary = 50000 },
                    new Employee { Id = 2, Name = "Raj", Department = "HR", Salary = 40000 },
                    new Employee { Id = 3, Name = "Amit", Department = "IT", Salary = 60000 }
                };


            // ----------> Where
            var itEmployees = employees.Where(e => e.Department == "IT");
            Console.WriteLine("------->Where");
            foreach (var emp in itEmployees)
            {
                Console.WriteLine(emp.Name);
            }

            // -----------> Select 
            var names = employees.Select(e => e.Name);
             Console.WriteLine("------->Select");
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }

            // ------------> Order By
            var sorted = employees.OrderBy(e => e.Salary);
             Console.WriteLine("------->Order By");
            foreach (var emp in sorted)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }

            // -------------> First or default
            var emp1 = employees.FirstOrDefault(e => e.Department == "HR");
             Console.WriteLine("------->First or Default");
            Console.WriteLine(emp1.Name);

            // -------------> Count 
            int count = employees.Count(e => e.Department == "IT");
             Console.WriteLine("------->Count");
            Console.WriteLine(count);


             Console.WriteLine("------->Multiple");
             var result = employees
                .Where(e => e.Department == "IT")
                .OrderBy(e => e.Name)
                .ToList();
            foreach (var emp in result)
            {
                Console.WriteLine(emp.Name +"--"+emp.Department);
            }


        }
    }
}