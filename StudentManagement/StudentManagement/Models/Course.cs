using StudentManagement.Interfaces;

namespace StudentManagement.Models
{
    public class Course : IPrintable
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CourseCode { get; set; }
        public int Credits { get; set; }
        public Teacher? Instructor { get; set; }
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();

        public Course(int id, string title, string courseCode, int credits)
        {
            Id = id;
            Title = title;
            CourseCode = courseCode;
            Credits = credits;
        }

        public void Print()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine($"  Course: {Title} ({CourseCode})");
            Console.WriteLine($"  Credits: {Credits}");
            Console.WriteLine($"  Instructor: {(Instructor != null ? Instructor.FullName : "TBA")}");
            Console.WriteLine($"  Enrolled Students ({EnrolledStudents.Count}):");
            if (EnrolledStudents.Count == 0)
                Console.WriteLine("    (none)");
            else
                foreach (var student in EnrolledStudents)
                    Console.WriteLine($"    - {student.FullName} ({student.StudentId})");
            Console.WriteLine("==============================================");
        }

        public override string ToString()
        {
            return $"[{CourseCode}] {Title} - {Credits} credits";
        }
    }
}
