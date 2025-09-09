using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace btTuan2
{
    class Student
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

    }
    internal class Program
    {
        static void HienThi(IEnumerable<Student> st)
        {
            Console.WriteLine("+----+------------+-----+");
            Console.WriteLine("| ID |    NAME    | AGE |");
            Console.WriteLine("+----+------------+-----+");
            foreach (var x in st)
            {
                Console.WriteLine($"| {x.Id,2} | {x.Name,-10} | {x.Age,3} |");
            }
            Console.WriteLine("+----+------------+-----+");
        }
        static void Main(string[] args)
        {
            List<Student> st = new List<Student>
            {
                new Student {Id = 1, Name = "Merida", Age = 16},
                new Student {Id = 2, Name = "Lo Lem", Age = 20},
                new Student {Id = 3, Name = "Anna", Age = 19},
                new Student {Id = 4, Name = "Tien Ca", Age = 15},
                new Student {Id = 5, Name = "Elsa", Age = 20}
            };

            //cau a
            Console.WriteLine("DS hoc sinh");
            var allStudents = st.Select(x => x);
            HienThi(allStudents);

            //cau b
            Console.WriteLine("\nDS hoc sinh tu 15 - 18 tuoi");
            var age15_18 = st.Where(x => x.Age >= 15 && x.Age <= 18);
            HienThi(age15_18);

            //cau c
            Console.WriteLine("\nHoc sinh co ten bat dau bang 'A'");
            var nameA = st.Where(x => x.Name.StartsWith("A"));
            HienThi(nameA);

            //cau d
            int sumAge = st.Sum(x => x.Age);
            Console.WriteLine("\nTong tuoi = " + sumAge);

            //cau e
            Console.WriteLine("\nHoc sinh co tuoi lon nhat");
            var maxAge = st.Max(x => x.Age);
            var ageMax = st.Where(x => x.Age == maxAge);
            HienThi(ageMax);

            //cau f
            Console.WriteLine("\nDS sap xep tang dan theo tuoi");
            var sortAge = st.OrderBy(x => x.Age);
            HienThi(sortAge);
        }
    }
}
