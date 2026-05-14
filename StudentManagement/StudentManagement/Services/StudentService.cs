using StudentManagement.Models;
using StudentManagement.Exceptions;

namespace StudentManagement.Services
{
    public class StudentService
    {
        private readonly List<Student> _students = new List<Student>();
        private int _nextId = 1;

        public Student AddStudent(string firstName, string lastName, string email, string studentId)
        {
            var student = new Student(_nextId++, firstName, lastName, email, studentId);
            _students.Add(student);
            return student;
        }

        public Student GetStudentById(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                throw new StudentNotFoundException(id);
            return student;
        }

        public List<Student> GetAllStudents()
        {
            return _students;
        }

        public void EnrollStudentInCourse(int studentId, Course course)
        {
            var student = GetStudentById(studentId);

            if (student.EnrolledCourses.Any(c => c.Id == course.Id))
            {
                Console.WriteLine($"  [Info] {student.FullName} is already enrolled in {course.Title}.");
                return;
            }

            student.EnrolledCourses.Add(course);
            course.EnrolledStudents.Add(student);
        }

        public void PrintAllStudents()
        {
            Console.WriteLine("\n========== ALL STUDENTS ==========");
            if (_students.Count == 0)
            {
                Console.WriteLine("No students registered.");
                return;
            }
            foreach (var student in _students)
                student.Print();
        }
    }
}
