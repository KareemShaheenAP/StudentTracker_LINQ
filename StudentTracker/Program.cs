using System.Xml.Linq;

namespace StudentTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> Students = new List<Student>()
            {
                new Student { Id = 1, Name = "Ahmed",Age = 20,Grade = 50},
                new Student { Id = 2, Name = "Mohamed",Age = 23,Grade = 60},
                new Student { Id = 3, Name = "Karim",Age = 15,Grade = 70},
                new Student { Id = 4, Name = "Ali",Age = 50,Grade = 90},
                new Student { Id = 5, Name = "mahmoud",Age = 60,Grade = 85},
                new Student { Id = 5, Name = "Sara",Age = 42,Grade = 95}
            };
            var res1 = Students.FindAll(x => x.Grade > 80).ToList();

            var res2 = Students.Find(x => x.Grade < 60);

            var index = Students.FindIndex(x => x.Name == "Sara");

            var passed = Students.All(x => x.Grade >= 60);

            var young = Students.Any(x => x.Age <20);

            var count = Students.Where(x => x.Grade > 80).Count();

            var Order = Students.OrderBy(x => x.Age);

            var names = Students.Select(s => s.Name);

            var student = Students.Single(s => s.Id == 3);

            var student2 = Students.SingleOrDefault(s => s.Id == 10);

            var firstStudent = Students.First();

            var firstStudentWithGrade = Students.FirstOrDefault( x => x.Grade < 60);

            var highestGrade = Students.Max(x => x.Grade);

            var lowestGrade = Students.Min(x => x.Grade);

            var avgGrade = Students.Average(x => x.Grade);

            var skipFirst = Students.Skip(2);

            var takeFirst = Students.Take(3);

            var lastStudent = Students.Last();

            var lastStudentWithGrade = Students.LastOrDefault(x => x.Grade < 60);

        }
    }
}
