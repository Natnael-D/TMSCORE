public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(
        Student? student,
        Course? course)
    {
        // Guard Clauses

        if (student is null)
            throw new ArgumentNullException(nameof(student));

        if (course is null)
            throw new ArgumentNullException(nameof(course));

        if (course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException(
                "Course is full."
            );



        // Pattern Matching (switch expression)

        string standing =
            student.GPA switch
            {
                >= 3.5m => "Honors",
                >= 2.5m => "GoodStanding",
                _ => "AcademicWarning"
            };

        Console.WriteLine(
            $"{student.Name} is in {standing}."
        );


        // Return enrollment

        return new EnrollmentRecord(
            student.Id,
            course.Code,
            DateTime.UtcNow
        );
    }
}