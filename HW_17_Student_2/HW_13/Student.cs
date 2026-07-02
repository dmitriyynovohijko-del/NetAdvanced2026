namespace HW_17
{
    internal class Student : Person
    {
        private int _course;

        private static int _countStudent = 0;

        public int Course
        {
            get { return _course; }

            set
            {
                if (value >= 1 && value <= 6)
                {
                    _course = value;
                }
                else
                {
                    Console.WriteLine("Course must be from 1 to 6");
                }
            }
        }

        public List<int> Grades { get; set; } = new List<int>();

        public double FinalGrade
        {
            get
            {
                if (Grades.Count == 0)
                {
                    return 0;
                }

                return Grades.Average();
            }
        }

        public Student(string firstName, string lastName, DateTime birthDay, int course)
            : base(firstName, lastName, birthDay)
        {
            Course = course;

            _countStudent++;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("=====STUDENT=====");

            base.PrintInfo();

            Console.WriteLine($"Course: {Course}");
            Console.WriteLine($"Grades count: {Grades.Count}");
            Console.WriteLine($"Final grade: {FinalGrade:F2}");
        }
    }
}