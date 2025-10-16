using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
    public interface IPrintable
    {
        void PrintInfo();
    }

    public class Book : IPrintable
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Книга: {Title}, Автор: {Author}");
        }
    }
    public class Magazine : IPrintable
    {
        public string Name { get; set; }
        public string Category { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Журнал: {Name}, Категория: {Category}");
        }
    }
    public interface IPerson
    {
        string GetDescription();
    }
    public class Student : IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Group { get; set; }

        public string GetDescription()
        {
            return $"Студент: {Name}, Возраст: {Age}, Группа: {Group}";
        }
    }
    public class Teacher : IPerson
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public string Subject { get; set; }

        public string GetDescription()
        {
            return $"Преподаватель: {Name}, Кафедра: {Department}, Предмет: {Subject}";
        }
    }
    class Program
    {
        public static async Task<int> GetDataAsync()
        {
            await Task.Delay(2000);
            return 42;
        }

        public static async Task<List<Student>> LoadStudentsAsync()
        {
            Console.WriteLine("Загрузка данных о студентах...");
            await Task.Delay(3000);

            return new List<Student>
            {
                new Student { Name = "Тимур", Age = 19, Group = "ИСП-231" },
                new Student { Name = "Магомед", Age = 21, Group = "ЭСП-210" },
                new Student { Name = "Исмаил", Age = 20, Group = "ИТИ-228" },
                new Student { Name = "Джамал", Age = 22, Group = "ЮСП-212" }
            };
        }

        static async Task Main(string[] args)
        {
            var student = new { Name = "Микаилов Ахмед", Age = 17, Group = "ИСП-231" };
            Console.WriteLine($"Студент: {student.Name}, Возраст: {student.Age}, Группа: {student.Group}");
            var students = new[]
            {
                new { Name = "Патимат Расулова", Age = 19, Group = "ИСП-231" },
                new { Name = "Ольга Викторовна", Age = 21, Group = "ИСП-232" },
                new { Name = "Макка Межиева", Age = 20, Group = "ЮСП-231" },
                new { Name = "Криштиану Роналду", Age = 22, Group = "ЭСП-233" }
            };

            Console.WriteLine("\nСписок студентов:");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("| Имя            | Возраст | Группа |");
            Console.WriteLine("------------------------------------------------");
            foreach (var s in students)
            {
                Console.WriteLine($"| {s.Name,-14} | {s.Age,-7} | {s.Group,-6} |");
            }
            Console.WriteLine("------------------------------------------------");
            List<int> numbers = Enumerable.Range(1, 20).ToList();
            Console.WriteLine("Все числа: " + string.Join(", ", numbers));
            List<int> evenNumbers = numbers.FindAll(n => n % 2 == 0);
            List<int> multiplesOfThree = numbers.FindAll(n => n % 3 == 0);
            Console.WriteLine("\nЧётные числа: " + string.Join(", ", evenNumbers));
            Console.WriteLine("Числа, кратные 3: " + string.Join(", ", multiplesOfThree));
            List<IPrintable> printableItems = new List<IPrintable>
            {
                new Book { Title = "Золотая рыбка", Author = "А. Пушкин" },
                new Magazine { Name = "Продукты", Category = "Популярный" },
                new Book { Title = "Преступление и наказание", Author = "Ф. Достоевский" },
                new Magazine { Name = "Лента", Category = "Все есть" }
            };
            foreach (var item in printableItems)
            {
                item.PrintInfo();
            }
            string[] cities = {
                "Москва", "Киев", "Хасавюрт", "Калининград",
                "Краснодар", "Махачкала", "Дербент"
            };
            Console.WriteLine("Все города: " + string.Join(", ", cities));
            Console.WriteLine("\n1. Города, начинающиеся на 'К':");
            var citiesStartingWithK = cities.Where(c => c.StartsWith("К"));
            foreach (var city in citiesStartingWithK)
            {
                Console.WriteLine($"   {city}");
            }
            Console.WriteLine("\n2. Города, отсортированные по длине названия:");
            var citiesSortedByLength = cities.OrderBy(c => c.Length);
            foreach (var city in citiesSortedByLength)
            {
                Console.WriteLine($"   {city} (длина: {city.Length})");
            }

            Console.WriteLine("\n3. Города длиной более 6 символов:");
            var longCities = cities.Where(c => c.Length > 6);
            foreach (var city in longCities)
            {
                Console.WriteLine($"   {city}");
            }
            Console.WriteLine("Ждём данные…");
            int result = await GetDataAsync();
            Console.WriteLine($"Данные получены! Результат: {result}");
            var loadedStudents = await LoadStudentsAsync();
            List<IPerson> people = new List<IPerson>();
            people.AddRange(loadedStudents);
            people.AddRange(new IPerson[]
            {
                new Teacher { Name = "Алиса Иванова", Department = "Информатика", Subject = "Программирование" },
                new Teacher { Name = "Денис Алесандрович", Department = "Математика", Subject = "Высшая математика" },
                new Teacher { Name = "Ольга Викторовна", Department = "Информатика", Subject = "Базы данных" },
                new Student { Name = "Артем", Age = 20, Group = "ИСП-245" },
                new Student { Name = "Анастасия", Age = 16, Group = "ЮСП-243" }
            });
            Console.WriteLine("\n1. Все студенты старше 20 лет:");
            var olderStudents = people.OfType<Student>().Where(s => s.Age > 20);
            foreach (var studentItem in olderStudents)
            {
                Console.WriteLine($"   {studentItem.GetDescription()}");
            }

            Console.WriteLine("\n2. Учителя с кафедры Информатика:");
            var csTeachers = people.OfType<Teacher>().Where(t => t.Department == "Информатика");
            foreach (var teacher in csTeachers)
            {
                Console.WriteLine($"   {teacher.GetDescription()}");
            }

            Console.WriteLine("\n3. Все люди, отсортированные по имени:");
            var sortedPeople = people.OrderBy(p => p.GetDescription());
            foreach (var person in sortedPeople)
            {
                Console.WriteLine($"   {person.GetDescription()}");
            }
          
        }
    }
