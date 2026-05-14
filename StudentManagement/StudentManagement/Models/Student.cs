using StudentManagement.Interfaces;

namespace StudentManagement.Models
{
    public class Student : Person, IPrintable
    {
        public string StudentId { get; set; }
        public List<Course> EnrolledCourses { get; set; } = new List<Course>();
        public List<Grade> Grades { get; set; } = new List<Grade>();

        public Student(int id, string firstName, string lastName, string email, string studentId)
            : base(id, firstName, lastName, email)
        {
            StudentId = studentId;
        }

        public double GetAverageGrade()
        {
            if (Grades.Count == 0) return 0;
            return Grades.Average(g => g.Value);
        }

        public void Print()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine($"  Student: {FullName}");
            Console.WriteLine($"  Student ID: {StudentId}");
            Console.WriteLine($"  Email: {Email}");
            Console.WriteLine($"  Enrolled Courses: {EnrolledCourses.Count}");
            foreach (var course in EnrolledCourses)
                Console.WriteLine($"    - {course.Title}");

            Console.WriteLine($"  Grades:");
            foreach (var grade in Grades)
                Console.WriteLine($"    - {grade.CourseName}: {grade.Value} ({grade.LetterGrade})");

            double avg = GetAverageGrade();
            if (avg > 0)
                Console.WriteLine($"  Average Grade: {avg:F2}");
            Console.WriteLine("==============================================");
        }
    }
}
