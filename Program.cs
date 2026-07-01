// Exercise 1 — Null Safety

string? region = null;

string? upperRegion = region?.ToUpper();

Console.WriteLine($"Region (conditional): {upperRegion}");

string displayRegion =
    region ?? "Unassigned";

Console.WriteLine(
    $"Region (coalesced): {displayRegion}");

region ??= "Addis Ababa";

Console.WriteLine(
    $"Region (assigned): {region}");


// Student variables

string studentName = "Abeba";

string studentId = "STU-001";

int enrollmentCount = 3;

decimal grantAmount = 1999.99m;

DateTime enrolledAt =
    DateTime.UtcNow;

string? campusRegion = null;

Console.WriteLine(
    $"Student: {studentName} ({studentId})");

Console.WriteLine(
    $"Courses: {enrollmentCount}");

Console.WriteLine(
    $"Grant: {grantAmount:F2}");

Console.WriteLine(
    $"Enrolled: {enrolledAt:yyyy-MM-dd}");

Console.WriteLine(
    $"Campus: {campusRegion ?? "Not assigned"}");



// Exercise 2 — Decimal

decimal grantPerStudent =
    1999.99m;

decimal totalAllocation =
    grantPerStudent * 100000m;

Console.WriteLine(
    $"Total allocated: {totalAllocation:F2}");



// Exercise 3 — Record

var enrollment =
    new EnrollmentRecord(
        "STU-001",
        "CS-401",
        DateTime.UtcNow);

Console.WriteLine(enrollment);

var corrected =
    enrollment with
    {
        CourseCode = "CS-402"
    };

Console.WriteLine(corrected);

var duplicate =
    new EnrollmentRecord(
        "STU-001",
        "CS-401",
        enrollment.EnrolledAt);

Console.WriteLine(
    $"Same data? {enrollment == duplicate}");



// Course test

var course =
    new Course
    {
        Code = "CS-401",
        Title = "Advanced C#",
        Capacity = 30
    };

Console.WriteLine(
    $"Course: {course.Title}");

try
{
    course.Capacity = -5;
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}



// Student test

var s =
    new Student
    {
        Id = "S1",
        Name = "Abeba",
        Age = 20,
        GPA = 3.8m
    };

Console.WriteLine(
    $"Student: {s.Name}, GPA: {s.GPA}");




// Exercise 3B

void PrintGradeReport(
    IEnumerable<IGradable> assessments)
{
    Console.WriteLine(
        "\n--- Grade Report ---");

    foreach (var item in assessments)
    {
        Console.WriteLine(
            $"{item.Title}: {item.CalculateGrade():F2}%");
    }
}


IGradable[] cohort =
[
    new Quiz
    {
        Title = "C# Basics",
        CorrectAnswers = 18,
        TotalQuestions = 20
    },

    new LabAssignment
    {
        Title = "Registration API",
        FunctionalityScore = 90m,
        CodeQualityScore = 85m
    }
];

PrintGradeReport(cohort);

Console.WriteLine("\n===== SESSION 2 =====");

var service =
    new EnrollmentService();


// TEST 1

var validStudent =
    new Student
    {
        Id = "S1",
        Name = "Abeba",
        Age = 20,
        GPA = 3.8m
    };

var validCourse =
    new Course
    {
        Code = "CS-401",
        Title = "Advanced C#",
        Capacity = 30
    };

var result =
    service.ProcessRegistration(
        validStudent,
        validCourse
    );

Console.WriteLine(
    $"Enrolled: {result.StudentId} in {result.CourseCode}"
);



// TEST 2

try
{
    service.ProcessRegistration(
        null,
        validCourse
    );
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(
        $"Guard caught: {ex.ParamName}"
    );
}



// TEST 3

var fullCourse =
    new Course
    {
        Code = "CS-402",
        Title = "Full Course",
        Capacity = 1
    };

fullCourse.EnrolledCount = 1;

try
{
    service.ProcessRegistration(
        validStudent,
        fullCourse
    );
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(
        $"Business rule: {ex.Message}"
    );
}