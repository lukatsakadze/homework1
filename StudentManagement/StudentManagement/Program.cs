using StudentManagement.Models;
using StudentManagement.Services;
using StudentManagement.Exceptions;

// ============================================================
//   STUDENT MANAGEMENT SYSTEM — Demo (Program.cs)
// ============================================================

var studentService = new StudentService();
var courseService  = new CourseService();
var gradingService = new GradingService(studentService, courseService);

Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║      STUDENT MANAGEMENT SYSTEM — DEMO       ║");
Console.WriteLine("╚══════════════════════════════════════════════╝\n");

// ── 1. Create Teachers ──────────────────────────────────────
Console.WriteLine(">>> Creating teachers...");
var teacher1 = new Teacher(1, "Alice", "Johnson",  "a.johnson@uni.edu",  "Computer Science");
var teacher2 = new Teacher(2, "Bob",   "Williams", "b.williams@uni.edu", "Mathematics");
Console.WriteLine($"  + {teacher1.FullName} ({teacher1.Department})");
Console.WriteLine($"  + {teacher2.FullName} ({teacher2.Department})");

// ── 2. Create Courses ───────────────────────────────────────
Console.WriteLine("\n>>> Creating courses...");
var cs101  = courseService.AddCourse("Introduction to C#",  "CS101",  4);
var cs201  = courseService.AddCourse("Data Structures",     "CS201",  3);
var math101 = courseService.AddCourse("Calculus I",         "MATH101", 3);
Console.WriteLine($"  + {cs101}");
Console.WriteLine($"  + {cs201}");
Console.WriteLine($"  + {math101}");

// ── 3. Assign Teachers to Courses ───────────────────────────
Console.WriteLine("\n>>> Assigning teachers to courses...");
courseService.AssignTeacher(cs101.Id,   teacher1);
courseService.AssignTeacher(cs201.Id,   teacher1);
courseService.AssignTeacher(math101.Id, teacher2);
Console.WriteLine($"  {teacher1.FullName} → {cs101.Title}, {cs201.Title}");
Console.WriteLine($"  {teacher2.FullName} → {math101.Title}");

// ── 4. Create Students ──────────────────────────────────────
Console.WriteLine("\n>>> Creating students...");
var student1 = studentService.AddStudent("Giorgi",  "Beridze",   "g.beridze@student.edu",   "STU-001");
var student2 = studentService.AddStudent("Mariam",  "Kvaratskhelia", "m.kvaratskhelia@student.edu", "STU-002");
var student3 = studentService.AddStudent("Luka",    "Chikuashvili", "l.chikuashvili@student.edu",  "STU-003");
Console.WriteLine($"  + {student1.FullName} ({student1.StudentId})");
Console.WriteLine($"  + {student2.FullName} ({student2.StudentId})");
Console.WriteLine($"  + {student3.FullName} ({student3.StudentId})");

// ── 5. Enroll Students in Courses ───────────────────────────
Console.WriteLine("\n>>> Enrolling students in courses...");
studentService.EnrollStudentInCourse(student1.Id, cs101);
studentService.EnrollStudentInCourse(student1.Id, cs201);
studentService.EnrollStudentInCourse(student1.Id, math101);

studentService.EnrollStudentInCourse(student2.Id, cs101);
studentService.EnrollStudentInCourse(student2.Id, math101);

studentService.EnrollStudentInCourse(student3.Id, cs201);
Console.WriteLine("  Enrollments complete.");

// ── 6. Add Grades ───────────────────────────────────────────
Console.WriteLine("\n>>> Adding grades...");
gradingService.AddGrade(student1.Id, cs101.Id,   92.5);
gradingService.AddGrade(student1.Id, cs201.Id,   85.0);
gradingService.AddGrade(student1.Id, math101.Id, 78.0);

gradingService.AddGrade(student2.Id, cs101.Id,   95.0);
gradingService.AddGrade(student2.Id, math101.Id, 88.5);

gradingService.AddGrade(student3.Id, cs201.Id,   70.0);
Console.WriteLine("  Grades recorded.");

// ── 7. Calculate & Print Average Grades ─────────────────────
Console.WriteLine("\n>>> Average grades per student:");
foreach (var student in studentService.GetAllStudents())
{
    double avg = gradingService.GetAverageGrade(student.Id);
    Console.WriteLine($"  {student.FullName}: {avg:F2}");
}

// ── 8. Print Full Information ────────────────────────────────
Console.WriteLine("\n\n=== FULL STUDENT REPORTS ===");
studentService.PrintAllStudents();

Console.WriteLine("\n=== FULL COURSE REPORTS ===");
courseService.PrintAllCourses();

Console.WriteLine("\n=== TEACHER DETAILS ===");
teacher1.Print();
teacher2.Print();

// ── 9. Error Handling Demo ──────────────────────────────────
Console.WriteLine("\n=== ERROR HANDLING DEMO ===\n");

// Test 1: StudentNotFoundException
Console.WriteLine("Test 1 — Looking up a non-existent student (ID: 999):");
try
{
    studentService.GetStudentById(999);
}
catch (StudentNotFoundException ex)
{
    Console.WriteLine($"  [CAUGHT] StudentNotFoundException: {ex.Message}");
}

// Test 2: CourseNotFoundException
Console.WriteLine("\nTest 2 — Looking up a non-existent course (ID: 999):");
try
{
    courseService.GetCourseById(999);
}
catch (CourseNotFoundException ex)
{
    Console.WriteLine($"  [CAUGHT] CourseNotFoundException: {ex.Message}");
}

// Test 3: InvalidGradeException — grade out of range
Console.WriteLine("\nTest 3 — Assigning an invalid grade (150):");
try
{
    gradingService.AddGrade(student1.Id, cs101.Id, 150);
}
catch (InvalidGradeException ex)
{
    Console.WriteLine($"  [CAUGHT] InvalidGradeException: {ex.Message}");
}

// Test 4: InvalidGradeException — student not enrolled in course
Console.WriteLine("\nTest 4 — Grading a student for a course they aren't enrolled in:");
try
{
    // student3 is only enrolled in CS201, not CS101
    gradingService.AddGrade(student3.Id, cs101.Id, 80);
}
catch (InvalidGradeException ex)
{
    Console.WriteLine($"  [CAUGHT] InvalidGradeException: {ex.Message}");
}

// Test 5: Duplicate enrollment (graceful info message)
Console.WriteLine("\nTest 5 — Enrolling a student in a course they already attend:");
studentService.EnrollStudentInCourse(student1.Id, cs101);

Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║           DEMO COMPLETE — All good!          ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
