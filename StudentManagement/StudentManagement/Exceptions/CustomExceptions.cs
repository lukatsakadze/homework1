namespace StudentManagement.Exceptions
{
    public class StudentNotFoundException : Exception
    {
        public int StudentId { get; }

        public StudentNotFoundException(int studentId)
            : base($"Student with ID {studentId} was not found.")
        {
            StudentId = studentId;
        }

        public StudentNotFoundException(string message) : base(message) { }
    }

    public class CourseNotFoundException : Exception
    {
        public int CourseId { get; }

        public CourseNotFoundException(int courseId)
            : base($"Course with ID {courseId} was not found.")
        {
            CourseId = courseId;
        }

        public CourseNotFoundException(string message) : base(message) { }
    }

    public class InvalidGradeException : Exception
    {
        public double AttemptedGrade { get; }

        public InvalidGradeException(double grade)
            : base($"Grade value {grade} is invalid. Grades must be between 0 and 100.")
        {
            AttemptedGrade = grade;
        }

        public InvalidGradeException(string message) : base(message) { }
    }
}
