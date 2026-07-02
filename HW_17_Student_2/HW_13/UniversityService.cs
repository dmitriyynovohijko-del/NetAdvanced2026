namespace HW_17
{
    internal class UniversityService
    {
        public List<Student> GetTopStudents(List<Student> allStudents)
        {
            double maxGrade = allStudents.Max(s => s.FinalGrade);

            return allStudents
                .Where(s => s.FinalGrade == maxGrade)
                .ToList();
        }

        public double GetGroupAverage(List<Student> allStudents)
        {
            if (allStudents.Count == 0)
            {
                return 0;
            }

            return allStudents.Average(s => s.FinalGrade);
        }

        public List<Student> FilterCourse(List<Student> allStudents, int course)
        {
            return allStudents
                .Where(s => s.Course == course)
                .ToList();
        }

        public List<Teacher> GetExperiencedTeachers(List<Teacher> teachers, int minYears)
        {
            return teachers
                .Where(t => t.ExperienceYears >= minYears)
                .ToList();
        }

        public Teacher GetTeacherWithMostCourses(List<Teacher> teachers)
        {
            return teachers
                .OrderByDescending(t => t.Courses.Count)
                .First();
        }
    }
}