namespace CourseWaitlist;

public sealed record Learner
{
    public Learner(string id, params string[] completedPrerequisites)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Learner id is required.", nameof(id));
        }

        Id = id.Trim();
        CompletedPrerequisites = new HashSet<string>(
            completedPrerequisites,
            StringComparer.OrdinalIgnoreCase);
    }

    public string Id { get; }

    public IReadOnlySet<string> CompletedPrerequisites { get; }

    public bool IsEligibleFor(string prerequisite) =>
        CompletedPrerequisites.Contains(prerequisite);
}
