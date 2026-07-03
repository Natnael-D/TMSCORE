// ============================================
// MODELS.CS - All domain models for TMS
// ============================================

// EXERCISE 3 - Part 1: EnrollmentRecord (Immutable)
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);

// EXERCISE 3 - Part 2: Course with validation using field keyword
public class Course
{
    public required string Code { get; init; }

    public required string Title
    {
        get => field;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Title cannot be empty or whitespace.", nameof(value));
    }

    // C# 14 Auto-property validation using 'field'
    public int Capacity
    {
        get => field;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "System constraint: Capacity must be greater than zero.");
    }

    public int EnrolledCount { get; set; }
}

// EXERCISE 3 - Part 3: Student with validated properties
public class Student
{
    public required string Id { get; init; }

    public required string Name
    {
        get => field;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Name cannot be empty or whitespace.", nameof(value));
    }

    public int Age
    {
        get => field;
        set => field = value is >= 16 and <= 100
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Age must be between 16 and 100.");
    }

    public decimal GPA
    {
        get => field;
        set => field = value is >= 0.0m and <= 4.0m
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "GPA must be between 0.0 and 4.0.");
    }
}

// EXERCISE 3B: Interface Contract
public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}

// Quiz implementation
public class Quiz : IGradable
{
    public string Title { get; }
    public int CorrectAnswers { get; }
    public int TotalQuestions { get; }

    public Quiz(string title, int correctAnswers, int totalQuestions)
    {
        Title = title;
        CorrectAnswers = correctAnswers;
        TotalQuestions = totalQuestions;
    }

    public decimal CalculateGrade()
    {
        return TotalQuestions > 0
            ? (CorrectAnswers / (decimal)TotalQuestions) * 100
            : 0m;
    }
}

// LabAssignment implementation
public class LabAssignment : IGradable
{
    public string Title { get; }
    public int FunctionalityScore { get; }
    public int CodeQualityScore { get; }
    public int MaxScore { get; }

    public LabAssignment(string title, int functionalityScore, int codeQualityScore, int maxScore)
    {
        Title = title;
        FunctionalityScore = functionalityScore;
        CodeQualityScore = codeQualityScore;
        MaxScore = maxScore;
    }

    public decimal CalculateGrade()
    {
        return MaxScore > 0
            ? ((FunctionalityScore + CodeQualityScore) / (decimal)MaxScore) * 100
            : 0m;
    }
}