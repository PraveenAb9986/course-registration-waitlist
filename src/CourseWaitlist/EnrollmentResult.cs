namespace CourseWaitlist;

public sealed record EnrollmentResult
{
    private EnrollmentResult(EnrollmentResultKind kind, string message)
    {
        Kind = kind;
        Message = message;
    }

    public EnrollmentResultKind Kind { get; }

    public string Message { get; }

    public static EnrollmentResult Enrolled(string learnerId) =>
        new(EnrollmentResultKind.Enrolled, $"Learner '{learnerId}' was enrolled.");

    public static EnrollmentResult Waitlisted(string learnerId) =>
        new(EnrollmentResultKind.Waitlisted, $"Learner '{learnerId}' was added to the waitlist.");

    public static EnrollmentResult AlreadyEnrolled(string learnerId) =>
        new(EnrollmentResultKind.AlreadyEnrolled, $"Learner '{learnerId}' is already enrolled.");

    public static EnrollmentResult AlreadyWaitlisted(string learnerId) =>
        new(EnrollmentResultKind.AlreadyWaitlisted, $"Learner '{learnerId}' is already waitlisted.");

    public static EnrollmentResult PrerequisiteNotMet(string learnerId) =>
        new(EnrollmentResultKind.PrerequisiteNotMet, $"Learner '{learnerId}' does not satisfy the prerequisite.");

    public static EnrollmentResult Dropped(string learnerId) =>
        new(EnrollmentResultKind.Dropped, $"Learner '{learnerId}' was dropped.");

    public static EnrollmentResult NotEnrolled(string learnerId) =>
        new(EnrollmentResultKind.NotEnrolled, $"Learner '{learnerId}' is not currently enrolled.");

    public static EnrollmentResult InvalidRequest(string message) =>
        new(EnrollmentResultKind.InvalidRequest, message);
}
