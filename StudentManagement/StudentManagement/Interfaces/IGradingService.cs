using StudentManagement.Models;

namespace StudentManagement.Interfaces
{
    public interface IGradingService
    {
        void AddGrade(int studentId, int courseId, double gradeValue);
        double GetAverageGrade(int studentId);
        List<Grade> GetGradesForStudent(int studentId);
        List<Grade> GetGradesForCourse(int courseId);
    }
}
