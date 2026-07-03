// ============================================
// ENROLLMENTSERVICE.CS
// ============================================

public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // TODO 1: Add guard clauses - fail fast
        // Check for null students and courses
        if (student is null)
            throw new ArgumentNullException(nameof(student), "Student cannot be null.");
        
        if (course is null)
            throw new ArgumentNullException(nameof(course), "Course cannot be null.");
        
        // Check if course has capacity
        if (course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException($"Course {course.Code} has reached maximum capacity.");
        
        // TODO 2: Use a switch expression on student.GPA to classify academic standing
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            < 2.5m => "Academic Warning"
        };
        
        Console.WriteLine($"{student.Name} is in {standing}.");
        
        // TODO 3: Return a new EnrollmentRecord
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }
}