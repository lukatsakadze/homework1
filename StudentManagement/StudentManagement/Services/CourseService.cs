using StudentManagement.Models;
using StudentManagement.Exceptions;

namespace StudentManagement.Services
{
    public class CourseService
    {
        private readonly List<Course> _courses = new List<Course>();
        private int _nextId = 1;

        public Course AddCourse(string title, string courseCode, int credits)
        {
            var course = new Course(_nextId++, title, courseCode, credits);
            _courses.Add(course);
            return course;
        }

        public Course GetCourseById(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
                throw new CourseNotFoundException(id);
            return course;
        }

        public List<Course> GetAllCourses()
        {
            return _courses;
        }

        public void AssignTeacher(int courseId, Teacher teacher)
        {
            var course = GetCourseById(courseId);
            course.Instructor = teacher;

            if (!teacher.TeachingCourses.Any(c => c.Id == courseId))
                teacher.TeachingCourses.Add(course);
        }

        public void PrintAllCourses()
        {
            Console.WriteLine("\n========== ALL COURSES ==========");
            if (_courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }
            foreach (var course in _courses)
                course.Print();
        }
    }
}
