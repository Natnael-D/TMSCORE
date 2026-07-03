// ============================================
// SESSION 1: THE DATA MODEL
// ============================================

// EXERCISE 1: Null Safety
Console.WriteLine("=== EXERCISE 1: Null Safety ===");

// Step 1 - See the compiler warnings (these would show as warnings in IDE)
// string region = null; // Compiler warning CS8600
// Console.WriteLine(region.ToUpper()); // Compiler warning CS8602

// Step 2 - Fix it three ways
string? region = null;

// Null-conditional operator '?.' - skip the call if null
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

// Null-coalescing operator '??' - provide a fallback value
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

// Null-coalescing assignment '??=' - assign only if currently null
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

Console.WriteLine();

// Step 3 - Declare first TMS variables
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m; // 'm' suffix marks a decimal literal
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

// EXERCISE 2: The Ministry Audit Failure (Primitives)
Console.WriteLine("=== EXERCISE 2: Ministry Audit Failure ===");

// Step 1 - See the bug (legacy implementation)
double grantPerStudentDouble = 1999.99;
double totalAllocationDouble = grantPerStudentDouble * 100_000;
Console.WriteLine($"Total allocated (double): {totalAllocationDouble}");

// Step 2 - Fix it with decimal
decimal grantPerStudentDecimal = 1999.99m;
decimal totalAllocationDecimal = grantPerStudentDecimal * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocationDecimal}");
Console.WriteLine($"Total allocated (formatted): {totalAllocationDecimal:F2}");

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 3: Pipeline Data Corruption (Encapsulation)
Console.WriteLine("=== EXERCISE 3: Pipeline Data Corruption ===");

// Step 2 - Test the EnrollmentRecord
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine($"Original: {enrollment}");

// Try to mutate it - uncomment to see compiler error
// enrollment.CourseCode = "HACKED"; // ERROR: init-only property

// Non-destructive copy - creates a NEW record with one field changed
var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine($"Corrected: {corrected}");

// Value equality - two records with the same data are equal
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}"); // True

Console.WriteLine();

// Test Course class with validation
Console.WriteLine("--- Course Validation ---");
var course = new Course
{
    Code = "CS-401",
    Title = "Advanced C#",
    Capacity = 30
};
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

// Invalid capacity - should throw
try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// Invalid title - should throw
try
{
    course.Title = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

Console.WriteLine();

// Test Student class
Console.WriteLine("--- Student Validation ---");
var student = new Student
{
    Id = "S1",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};
Console.WriteLine($"Student: {student.Name}, GPA: {student.GPA}");

// Invalid student - should throw
try
{
    var invalidStudent = new Student
    {
        Id = "S2",
        Name = "",
        Age = 20,
        GPA = 3.0m
    };
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

try
{
    var invalidStudent = new Student
    {
        Id = "S3",
        Name = "Test",
        Age = 12,
        GPA = 3.0m
    };
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

try
{
    var invalidStudent = new Student
    {
        Id = "S4",
        Name = "Test",
        Age = 20,
        GPA = 5.0m
    };
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 3B: Interface Contract Wiring
Console.WriteLine("=== EXERCISE 3B: Interface Contracts ===");

// Create quiz and lab assignments
var quiz = new Quiz("C# Basics", 18, 20);
var lab = new LabAssignment("Registration API", 45, 50, 40);

// Process through the same method
PrintGradeReport(new IGradable[] { quiz, lab });

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// Helper method for PrintGradeReport
static void PrintGradeReport(IEnumerable<IGradable> items)
{
    Console.WriteLine("Grade Report");
    foreach (var item in items)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}

Console.WriteLine();
Console.WriteLine("=== SESSION 1 CHECKPOINT COMPLETE ===");
Console.WriteLine("All exercises in Session 1 completed successfully!");

// ============================================
// SESSION 2: QUERY AND CLASSIFICATION
// ============================================

// EXERCISE 4: Defeating the "Pyramid of Doom"
Console.WriteLine("=== EXERCISE 4: Guard Clauses & Pattern Matching ===");

var service = new EnrollmentService();

// Test 1: Valid registration
var validStudent = new Student
{
    Id = "S1",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};

var validCourse = new Course
{
    Code = "CS-401",
    Title = "Advanced C#",
    Capacity = 30
};

var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");

Console.WriteLine();

// Test 2: Null student should throw
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"Guard caught: {ex.ParamName}");
}

// Test 3: Full course should throw
var fullCourse = new Course
{
    Code = "CS-402",
    Title = "Full Course",
    Capacity = 1
};
fullCourse.EnrolledCount = 1;

try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Business rule: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine();

// EXERCISE 5: The Analytics Dashboard
Console.WriteLine("=== EXERCISE 5: Collections & LINQ ===");

// Step 1: Create the student data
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

// Step 2: Build the Honors Leaderboard
var leaderboard = students
    .Where(s => s.GPA >= 3.5m)           // TODO 1: Extract Honors students
    .OrderByDescending(s => s.GPA)       // TODO 2: Sort by GPA descending
    .Select(s => s.Name)                 // TODO 3: Project to Name only
    .ToList();                           // TODO 4: Materialize

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");
foreach (var name in leaderboard)
{
    Console.WriteLine($"- {name}");
}

Console.WriteLine();

// Step 3: Class Average
// TODO 5: Calculate average GPA
decimal averageGpa = students.Average(s => s.GPA);
Console.WriteLine($"Class Average GPA: {averageGpa:F2}");

Console.WriteLine();

// Step 4: Group by Academic Standing
// TODO 6: Use GroupBy with a switch expression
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
    foreach (var s in group)
    {
        Console.WriteLine($"  {s.Name} GPA: {s.GPA}");
    }
}

Console.WriteLine();

// Step 5: Collection Expressions with Spread
// TODO 7: Use spread operator
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses = [.. backendCourses, .. frontendCourses, "Capstone"];
Console.WriteLine($"Full curriculum: {string.Join(", ", allCourses)}");

Console.WriteLine();
Console.WriteLine("=== SESSION 2 CHECKPOINT COMPLETE ===");
