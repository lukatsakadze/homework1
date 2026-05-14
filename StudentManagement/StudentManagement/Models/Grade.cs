namespace StudentManagement.Models
{
    public class Grade
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public double Value { get; set; }
        public DateTime DateAssigned { get; set; }

        public Grade(int studentId, int courseId, string courseName, double value)
        {
            StudentId = studentId;
            CourseId = courseId;
            CourseName = courseName;
            Value = value;
            DateAssigned = DateTime.Now;
        }

        public string LetterGrade => Value switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };

        public override string ToString()
        {
            return $"Course: {CourseName} | Grade: {Value} ({LetterGrade}) | Date: {DateAssigned:yyyy-MM-dd}";
        }
    }
}
