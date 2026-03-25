namespace C__Homework10
{
    class Employee
    {
        public string name;
        public string position;
        public double salary;
        public string email;
    }
    internal class Program
    {
        static List<Employee> employees = new List<Employee>();

        static void add()
        {
            Employee e = new Employee();

            Console.Write("Name: ");
            e.name = Console.ReadLine();

            Console.Write("Position: ");
            e.position = Console.ReadLine();

            Console.Write("Salary: ");
            e.salary = double.Parse(Console.ReadLine());

            Console.Write("Email: ");
            e.email = Console.ReadLine();

            employees.Add(e);
        }

        static void show()
        {
            for (int i = 0; i < employees.Count; i++)
            {
                Console.WriteLine(i + ": " +
                    employees[i].name + ", " +
                    employees[i].position + ", " +
                    employees[i].salary + ", " +
                    employees[i].email);
            }
        }

        static void remove()
        {
            show();
            Console.Write("Index: ");
            int index = int.Parse(Console.ReadLine());

            if (index >= 0 && index < employees.Count)employees.RemoveAt(index);
        }

        static void edit()
        {
            show();
            Console.Write("Index: ");
            int index = int.Parse(Console.ReadLine());

            if (index >= 0 && index < employees.Count)
            {
                Console.Write("New name: ");
                employees[index].name = Console.ReadLine();

                Console.Write("New position: ");
                employees[index].position = Console.ReadLine();

                Console.Write("New salary: ");
                employees[index].salary = double.Parse(Console.ReadLine());

                Console.Write("New email: ");
                employees[index].email = Console.ReadLine();
            }
        }

        static void search()
        {
            Console.Write("Enter name: ");
            string text = Console.ReadLine();

            for (int i = 0; i < employees.Count; i++)
            {
                if (employees[i].name.Contains(text))
                {
                    Console.WriteLine(employees[i].name + ", " + employees[i].position);
                }
            }
        }

        static void sort()
        {
            for (int i = 0; i < employees.Count - 1; i++)
            {
                for (int j = i + 1; j < employees.Count; j++)
                {
                    if (employees[i].salary > employees[j].salary)
                    {
                        Employee temp = employees[i];
                        employees[i] = employees[j];
                        employees[j] = temp;
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n1 add");
                Console.WriteLine("2 remove");
                Console.WriteLine("3 edit");
                Console.WriteLine("4 show");
                Console.WriteLine("5 search");
                Console.WriteLine("6 sort");
                Console.WriteLine("0 exit");

                int answer = int.Parse(Console.ReadLine());

                if (answer == 1) add();
                else if (answer == 2) remove();
                else if (answer == 3) edit();
                else if (answer == 4) show();
                else if (answer == 5) search();
                else if (answer == 6) sort();
                else if (answer == 0) break;
            }
        }
    }
}
