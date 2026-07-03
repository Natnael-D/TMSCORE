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

