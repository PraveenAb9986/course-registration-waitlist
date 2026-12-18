namespace CourseWaitlist;

public sealed class CourseOffering
{
    private const string Prerequisite = "CS101";
    private readonly object _gate = new();
    private readonly Dictionary<string, Learner> _waitlistedLearners = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _waitlistOrder = new();
    private readonly HashSet<string> _enrolledLearnerIds = new(StringComparer.OrdinalIgnoreCase);

    public CourseOffering(string offeringId, int capacity)
    {
        if (string.IsNullOrWhiteSpace(offeringId))
        {
            throw new ArgumentException("Offering id is required.", nameof(offeringId));
        }

        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative.");
        }

        OfferingId = offeringId.Trim();
        Capacity = capacity;
    }

    public string OfferingId { get; }

    public int Capacity { get; }

    public EnrollmentResult Enroll(Learner? learner)
    {
        if (learner is null)
        {
            return EnrollmentResult.InvalidRequest("Learner is required.");
        }

        lock (_gate)
        {
            if (_enrolledLearnerIds.Contains(learner.Id))
            {
                return EnrollmentResult.AlreadyEnrolled(learner.Id);
            }

            if (!_waitlistedLearners.TryGetValue(learner.Id, out _))
            {
                if (!learner.IsEligibleFor(Prerequisite))
                {
                    return EnrollmentResult.PrerequisiteNotMet(learner.Id);
                }
            }

            if (_waitlistedLearners.ContainsKey(learner.Id))
            {
                return EnrollmentResult.AlreadyWaitlisted(learner.Id);
            }

            if (_enrolledLearnerIds.Count < Capacity)
            {
                _enrolledLearnerIds.Add(learner.Id);
                return EnrollmentResult.Enrolled(learner.Id);
            }

            _waitlistedLearners.Add(learner.Id, learner);
            _waitlistOrder.Add(learner.Id);
            return EnrollmentResult.Waitlisted(learner.Id);
        }
    }

    public EnrollmentResult Drop(string? learnerId)
    {
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return EnrollmentResult.InvalidRequest("Learner id is required.");
        }

        var normalizedLearnerId = learnerId.Trim();

        lock (_gate)
        {
            if (!_enrolledLearnerIds.Remove(normalizedLearnerId))
            {
                return EnrollmentResult.NotEnrolled(normalizedLearnerId);
            }

            PromoteEligibleLearners();
            return EnrollmentResult.Dropped(normalizedLearnerId);
        }
    }

    public CourseOfferingState GetState()
    {
        lock (_gate)
        {
            return new CourseOfferingState
            {
                OfferingId = OfferingId,
                Capacity = Capacity,
                EnrolledCount = _enrolledLearnerIds.Count,
                AvailableSeats = Capacity - _enrolledLearnerIds.Count,
                EnrolledLearnerIds = _enrolledLearnerIds
                    .OrderBy(id => id, StringComparer.OrdinalIgnoreCase)
                    .ToArray(),
                WaitlistedLearnerIds = _waitlistOrder
                    .Where(_waitlistedLearners.ContainsKey)
                    .ToArray()
            };
        }
    }

    private void PromoteEligibleLearners()
    {
        var retainedWaitlist = new List<string>();

        for (var index = 0; index < _waitlistOrder.Count; index++)
        {
            if (_enrolledLearnerIds.Count >= Capacity)
            {
                retainedWaitlist.AddRange(_waitlistOrder.Skip(index));
                break;
            }

            var learnerId = _waitlistOrder[index];

            if (!_waitlistedLearners.TryGetValue(learnerId, out var learner))
            {
                continue;
            }

            if (learner.IsEligibleFor(Prerequisite))
            {
                _waitlistedLearners.Remove(learnerId);
                _enrolledLearnerIds.Add(learnerId);
            }
            else
            {
                retainedWaitlist.Add(learnerId);
            }
        }

        _waitlistOrder.Clear();
        _waitlistOrder.AddRange(retainedWaitlist);

        foreach (var learnerId in _waitlistedLearners.Keys
                     .Where(id => !_waitlistOrder.Contains(id, StringComparer.OrdinalIgnoreCase))
                     .ToArray())
        {
            _waitlistedLearners.Remove(learnerId);
        }
    }
}
