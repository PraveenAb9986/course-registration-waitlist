namespace CourseWaitlist;

public sealed record CourseOfferingState
{
    public required string OfferingId { get; init; }

    public required int Capacity { get; init; }

    public required int EnrolledCount { get; init; }

    public required int AvailableSeats { get; init; }

    public required IReadOnlyList<string> EnrolledLearnerIds { get; init; }

    public required IReadOnlyList<string> WaitlistedLearnerIds { get; init; }
}
