using StudentManagement.Interfaces;
using StudentManagement.Models;
using StudentManagement.Exceptions;

namespace StudentManagement.Services
{
    public class GradingService : IGradingService
    {
        private readonly StudentService _studentService;
        private readonly CourseService _courseService;

        public GradingService(StudentService studentService, CourseService courseService)
        {
            _studentService = studentService;
            _courseService = courseService;
        }

        public void AddGrade(int studentId, int courseId, double gradeValue)
        {
            if (gradeValue < 0 || gradeValue > 100)
                throw new InvalidGradeException(gradeValue);

            var student = _studentService.GetStudentById(studentId);
            var course = _courseService.GetCourseById(courseId);

            if (!student.EnrolledCourses.Any(c => c.Id == courseId))
                throw new InvalidGradeException(
                    $"Student '{student.FullName}' is not enrolled in course '{course.Title}'.");

            // Update existing grade if it exists, otherwise add new
            var existing = student.Grades.FirstOrDefault(g => g.CourseId == courseId);
            if (existing != null)
                student.Grades.Remove(existing);

            var grade = new Grade(studentId, courseId, course.Title, gradeValue);
            student.Grades.Add(grade);
        }

        public double GetAverageGrade(int studentId)
        {
            var student = _studentService.GetStudentById(studentId);
            return student.GetAverageGrade();
        }

        public List<Grade> GetGradesForStudent(int studentId)
        {
            var student = _studentService.GetStudentById(studentId);
            return student.Grades;
        }

        public List<Grade> GetGradesForCourse(int courseId)
        {
            var course = _courseService.GetCourseById(courseId);
            var allStudents = _studentService.GetAllStudents();

            return allStudents
                .SelectMany(s => s.Grades)
                .Where(g => g.CourseId == courseId)
                .ToList();
        }
    }
}
