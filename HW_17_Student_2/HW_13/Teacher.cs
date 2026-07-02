namespace HW_17
{
    internal class Teacher : Person
    {
        private string _department;
        private string _academicTitle;
        private DateTime _hireDate;

        public string Department
        {
            get => _department;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Department cannot be empty.", nameof(Department));
                }

                _department = value;

            }
        }

        public string AcademicTitle
        {
            get => _academicTitle;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Academic title cannot be empty.",nameof(AcademicTitle));
                }
                _academicTitle = value;
            }
        }

        public List<string> Courses { get; set; } = new();

        public DateTime HireDate
        {
            get => _hireDate;
            set
            {
                if (value > DateTime.Today)
                {
                    throw new ArgumentOutOfRangeException(nameof(HireDate),"Hire date cannot be in the future.");
                }
                    
                if (value < DateTime.Today.AddYears(-70))
                {
                    throw new ArgumentOutOfRangeException(nameof(HireDate),"Hire date is unrealistically old.");
                }
                    
                _hireDate = value;
            }
        }

        public int ExperienceYears
        {
            get
            {
                int years = DateTime.Today.Year - HireDate.Year;

                if (HireDate > DateTime.Today.AddYears(-years))
                {
                    years--;
                }
                return years;
            }
        }
        public Teacher(string firstName,string lastName,DateTime birthDay,string department,string academicTitle)
            : base(firstName, lastName, birthDay)
        {
            Department = department;
            AcademicTitle = academicTitle;
        }

        public Teacher(string firstName,string lastName,DateTime birthDay,string department,string academicTitle,DateTime hireDate)
            : this(firstName, lastName, birthDay, department, academicTitle)
        {
            HireDate = hireDate;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("===== TEACHER =====");

            base.PrintInfo();

            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Academic title: {AcademicTitle}");
            Console.WriteLine($"Experience: {ExperienceYears} years");

            if (Courses.Count > 0)
            {
                Console.WriteLine($"Courses: {string.Join(", ", Courses)}");
            }
            else
            {
                Console.WriteLine("Courses are not assigned yet");
            }
        }
    }
}