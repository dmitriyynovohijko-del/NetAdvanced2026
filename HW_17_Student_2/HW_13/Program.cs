namespace HW_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student("Ivan","Rybka",new DateTime(2000, 1, 1),2)
                {
                    Grades = new List<int> { 70, 80, 90 }
                },

                new Student("Petro","Gabko",new DateTime(1999, 5, 5),3)
                {
                    Grades = new List<int> { 60, 65, 70 }
                },

                new Student("Anna","Glushko",new DateTime(2001, 7, 7),2)
                {
                    Grades = new List<int> { 90, 95, 100 }
                }
            };

            Teacher teacher = new Teacher("Oleg", "Ivanov", new DateTime(1980, 3, 10), "Computer Science", "Professor",
                new DateTime(2010, 9, 1));

            teacher.Courses.Add("C#");
            teacher.Courses.Add("OOP");
            teacher.Courses.Add("Algorithms");

            
            foreach (var student in students)
            {
                student.PrintInfo();
                Console.WriteLine();
            }

            teacher.PrintInfo();

            UniversityService service = new UniversityService();

            Console.WriteLine("\n=====TOP STUDENTS=====");

            var topStudents = service.GetTopStudents(students);

            foreach (var student in topStudents)
            {
                Console.WriteLine(
                    $"{student.FirstName} {student.LastName} - {student.FinalGrade:F2}");
            }

            Console.WriteLine();

            Console.WriteLine(
                $"Group average: {service.GetGroupAverage(students):F2}");

            Console.WriteLine("\n=====COURSE 2 STUDENTS=====");

            var courseStudents = service.FilterCourse(students, 2);

            foreach (var student in courseStudents)
            {
                Console.WriteLine(
                    $"{student.FirstName} {student.LastName}");
            }

            Console.ReadLine();
        }
    }
}