using System.Diagnostics;

// ============================================
// SESSION 1: THE DATA MODEL
// ============================================

Console.WriteLine("=== SESSION 1: THE DATA MODEL ===");

// EXERCISE 1: Null Safety
Console.WriteLine("\n--- Exercise 1: Null Safety ---");
string? region = null;
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 2: The Ministry Audit Failure
Console.WriteLine("=== EXERCISE 2: Ministry Audit Failure ===");
double grantPerStudentDouble = 1999.99;
double totalAllocationDouble = grantPerStudentDouble * 100_000;
Console.WriteLine($"Total allocated (double): {totalAllocationDouble}");

decimal grantPerStudentDecimal = 1999.99m;
decimal totalAllocationDecimal = grantPerStudentDecimal * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocationDecimal:F2}");

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 3: Encapsulation
Console.WriteLine("=== EXERCISE 3: Encapsulation ===");
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine($"Original: {enrollment}");
var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine($"Corrected: {corrected}");
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}");

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

try { course.Capacity = -5; }
catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

try { course.Title = ""; }
catch (ArgumentException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

var student = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
Console.WriteLine($"Student: {student.Name}, GPA: {student.GPA}");

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 3B: Interface Contracts
Console.WriteLine("=== EXERCISE 3B: Interface Contracts ===");
var quiz = new Quiz("C# Basics", 18, 20);
var lab = new LabAssignment("Registration API", 45, 50, 40);
PrintGradeReport(new IGradable[] { quiz, lab });

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// ============================================
// SESSION 2: QUERY AND CLASSIFICATION
// ============================================

Console.WriteLine("=== SESSION 2: QUERY AND CLASSIFICATION ===");

// EXERCISE 4: Guard Clauses
Console.WriteLine("\n--- Exercise 4: Guard Clauses ---");
var service = new EnrollmentService();
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };

var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");

try { service.ProcessRegistration(null, validCourse); }
catch (ArgumentNullException ex) { Console.WriteLine($"Guard caught: {ex.ParamName}"); }

var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 };
fullCourse.EnrolledCount = 1;
try { service.ProcessRegistration(validStudent, fullCourse); }
catch (InvalidOperationException ex) { Console.WriteLine($"Business rule: {ex.Message}"); }

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 5: LINQ
Console.WriteLine("=== EXERCISE 5: Collections & LINQ ===");
List<Student> students = new()
{
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m },
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m },
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m },
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m },
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m },
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m }
};

var leaderboard = students
    .Where(s => s.GPA >= 3.5m)
    .OrderByDescending(s => s.GPA)
    .Select(s => s.Name)
    .ToList();

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");
foreach (var name in leaderboard) Console.WriteLine($"- {name}");

decimal averageGpa = students.Average(s => s.GPA);
Console.WriteLine($"Class Average GPA: {averageGpa:F2}");

var standingGroups = students.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    < 2.0m => "Academic Warning"
});

Console.WriteLine("--- Academic Standing Report ---");
foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    foreach (var s in group) Console.WriteLine($"  {s.Name} GPA: {s.GPA}");
}

string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses = [.. backendCourses, .. frontendCourses, "Capstone"];
Console.WriteLine($"\nFull curriculum: {string.Join(", ", allCourses)}");

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// ============================================
// SESSION 3: ASYNC AND RESILIENCE
// ============================================

Console.WriteLine("=== SESSION 3: ASYNC AND RESILIENCE ===");

// EXERCISE 6: Async/Await
Console.WriteLine("\n--- Exercise 6: Async Performance ---");
var sw = Stopwatch.StartNew();

// Blocking
for (int i = 0; i < 5; i++) Thread.Sleep(300);
Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

// Async sequential
sw.Restart();
for (int i = 0; i < 5; i++) await Task.Delay(300);
Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");

// Async parallel
sw.Restart();
var delayTasks = Enumerable.Range(0, 5).Select(_ => Task.Delay(300));
await Task.WhenAll(delayTasks);
Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 6 Part B: The TMS Enrollment Engine
Console.WriteLine("=== EXERCISE 6 Part B: TMS Enrollment Engine ===");

// Define fetch methods
async Task<Student> FetchStudentAsync(string id)
{
    Console.WriteLine($"Fetching {id}...");
    await Task.Delay(300);
    return new Student
    {
        Id = id,
        Name = $"Student-{id}",
        Age = 20,
        GPA = id switch
        {
            "S1" => 3.8m,
            "S2" => 2.4m,
            "S3" => 3.5m,
            "S4" => 1.9m,
            "S5" => 3.2m,
            _ => 2.5m
        }
    };
}

async Task<Course> FetchCourseAsync(string code)
{
    Console.WriteLine($"Fetching course {code}...");
    await Task.Delay(200);
    return new Course
    {
        Code = code,
        Title = $"Course-{code}",
        Capacity = code switch
        {
            "CRS-101" => 2,
            "CRS-201" => 30,
            "CRS-301" => 15,
            _ => 25
        }
    };
}

// Load in parallel
sw.Restart();
string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];

var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

Student[] loadedStudents = await Task.WhenAll(studentTasks);
Course[] loadedCourses = await Task.WhenAll(courseTasks);

Console.WriteLine($"\nLoaded {loadedStudents.Length} students and {loadedCourses.Length} courses in {sw.ElapsedMilliseconds}ms");
foreach (var s in loadedStudents)
{
    Console.WriteLine($"  {s.Name} GPA: {s.GPA}");
}

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// Enrollment Processing
Console.WriteLine("=== Enrollment Processing ===");
var enrollCourse = loadedCourses.First(c => c.Code == "CRS-101");
var enrollments = new List<EnrollmentRecord>();
var failures = new List<string>();

sw.Restart();
foreach (var s in loadedStudents)
{
    try
    {
        var record = service.ProcessRegistration(s, enrollCourse);
        enrollCourse.EnrolledCount++;
        enrollments.Add(record);
        Console.WriteLine($"Enrolled: {s.Name}");
    }
    catch (InvalidOperationException ex)
    {
        failures.Add($"{s.Name}: {ex.Message}");
        Console.WriteLine($"Rejected: {s.Name} - {ex.Message}");
    }
}
Console.WriteLine($"\nEnrollment completed in {sw.ElapsedMilliseconds}ms");

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 7: Custom Exceptions
Console.WriteLine("=== EXERCISE 7: Custom Exceptions ===");
try
{
    throw new CapacityReachedException("CRS-999");
}
catch (CapacityReachedException ex)
{
    Console.WriteLine($"Domain exception caught:");
    Console.WriteLine($"  Course: {ex.CourseCode}");
    Console.WriteLine($"  Message: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 7B: Enrollment Report
Console.WriteLine("=== EXERCISE 7B: Enrollment Report ===");
sw.Stop();
decimal classAvg = loadedStudents.Length > 0 ? loadedStudents.Average(s => s.GPA) : 0m;

Console.WriteLine("\n======== ENROLLMENT SUMMARY =========");
Console.WriteLine($"Total students loaded: {loadedStudents.Length}");
Console.WriteLine($"Successful enrollments: {enrollments.Count}");
Console.WriteLine($"Failed enrollments: {failures.Count}");
Console.WriteLine($"Class average GPA: {classAvg:F2}");
Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");

if (failures.Count > 0)
{
    Console.WriteLine("\n--- Failure Details ---");
    foreach (var failure in failures) Console.WriteLine($"  {failure}");
}
Console.WriteLine("================================");

Console.WriteLine();
Console.WriteLine("=== SESSION 3 CHECKPOINT COMPLETE ===");

// EXERCISE 6B: Safe Fire-and-Forget (Optional)
Console.WriteLine("\n=== EXERCISE 6B: Safe Fire-and-Forget (Optional) ===");

async Task SendConfirmationAsync(Student studentToConfirm)  // FIXED: Renamed parameter to avoid conflict
{
    try
    {
        await Task.Delay(100);
        Console.WriteLine($"Email sent to {studentToConfirm.Name}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Email failed for {studentToConfirm.Name}: {ex.Message}");
    }
}

// Send confirmations for first 2 students
foreach (var s in loadedStudents.Take(2))
{
    _ = SendConfirmationAsync(s);
}

await Task.Delay(150);

Console.WriteLine();
Console.WriteLine("=== OPTIONAL EXTENSION: Delegates & Lambdas ===");

// Test the delegate
var serviceWithDelegate = new EnrollmentServiceWithDelegate();
serviceWithDelegate.OnEnrollmentFinalized = s =>
    Console.WriteLine($"SMS SENT: Welcome to the TMS, {s.Name}!");

serviceWithDelegate.FinalizeEnrollment(validStudent);

Console.WriteLine();
Console.WriteLine("=== ALL SESSIONS COMPLETE ===");
Console.WriteLine("Your TMS Core is now production-ready!");

// ============================================
// HELPER METHODS (Must be outside top-level statements)
// ============================================

static void PrintGradeReport(IEnumerable<IGradable> items)
{
    Console.WriteLine("Grade Report");
    foreach (var item in items)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}

// ============================================
// CLASS DEFINITIONS (Must be outside top-level statements)
// ============================================

public class EnrollmentServiceWithDelegate
{
    public Action<Student>? OnEnrollmentFinalized { get; set; }

    public void FinalizeEnrollment(Student student)
    {
        Console.WriteLine($"Persisting to database...");
        OnEnrollmentFinalized?.Invoke(student);
    }
}