using StudentManagement.Interfaces;

namespace StudentManagement.Models
{
    public class Teacher : Person, IPrintable
    {
        public string Department { get; set; }
        public List<Course> TeachingCourses { get; set; } = new List<Course>();

        public Teacher(int id, string firstName, string lastName, string email, string department)
            : base(id, firstName, lastName, email)
        {
            Department = department;
        }

        public void Print()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine($"  Teacher: {FullName}");
            Console.WriteLine($"  Email: {Email}");
            Console.WriteLine($"  Department: {Department}");
            Console.WriteLine($"  Teaching Courses:");
            if (TeachingCourses.Count == 0)
                Console.WriteLine("    (none assigned)");
            else
                foreach (var course in TeachingCourses)
                    Console.WriteLine($"    - {course.Title}");
            Console.WriteLine("==============================================");
        }
    }
}
