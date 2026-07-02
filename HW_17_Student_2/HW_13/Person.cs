namespace HW_17
{
    internal class Person
    {
        public const string Institution = "Higher Education Institution";

        private DateTime _birthDay;

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Guid ID { get; init; } = Guid.NewGuid();

        public Person(string firstName, string lastName, DateTime birthDay)
        {
            FirstName = firstName;
            LastName = lastName;
            _birthDay = birthDay;
        }

        public int GetAge()
        {
            DateTime today = DateTime.Today;

            int age = today.Year - _birthDay.Year;

            if (_birthDay > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Institution:{Institution}");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"BirthDay: {_birthDay.ToShortDateString()}");
            Console.WriteLine($"Age: {GetAge()}");
        }
    }
}