namespace CourseWaitlist.Tests;

public class CourseOfferingTests
{
    [Fact]
    public void Enroll_WhenSeatAvailableAndEligible_EnrollsLearner()
    {
        var course = CreateCourse(capacity: 2);

        var result = course.Enroll(Learner("learner-1"));

        Assert.Equal(EnrollmentResultKind.Enrolled, result.Kind);
        Assert.Equal(1, course.GetState().EnrolledCount);
        Assert.Equal(1, course.GetState().AvailableSeats);
    }

    [Fact]
    public void Enroll_WhenFullAndEligible_AddsLearnerToWaitlistOnce()
    {
        var course = CreateCourse(capacity: 1);
        Assert.Equal(EnrollmentResultKind.Enrolled,
            course.Enroll(Learner("learner-1")).Kind);

        var first = course.Enroll(Learner("learner-2"));
        var duplicate = course.Enroll(Learner("learner-2"));

        Assert.Equal(EnrollmentResultKind.Waitlisted, first.Kind);
        Assert.Equal(EnrollmentResultKind.AlreadyWaitlisted, duplicate.Kind);
        Assert.Equal(new[] { "learner-2" }, course.GetState().WaitlistedLearnerIds);
    }

    [Fact]
    public void Enroll_WhenDuplicate_LeavesStateUnchanged()
    {
        var course = CreateCourse(capacity: 2);
        course.Enroll(Learner("learner-1"));
        var stateBefore = course.GetState();

        var result = course.Enroll(Learner("learner-1"));

        Assert.Equal(EnrollmentResultKind.AlreadyEnrolled, result.Kind);
        var stateAfter = course.GetState();
        Assert.Equal(stateBefore.EnrolledCount, stateAfter.EnrolledCount);
        Assert.Equal(stateBefore.AvailableSeats, stateAfter.AvailableSeats);
        Assert.Equal(stateBefore.EnrolledLearnerIds, stateAfter.EnrolledLearnerIds);
        Assert.Equal(stateBefore.WaitlistedLearnerIds, stateAfter.WaitlistedLearnerIds);
    }

    [Fact]
    public void Enroll_WhenPrerequisiteMissing_RejectsWithoutWaitlisting()
    {
        var course = CreateCourse(capacity: 1);
        course.Enroll(Learner("learner-1"));

        var result = course.Enroll(new Learner("learner-2", "MATH101"));

        Assert.Equal(EnrollmentResultKind.PrerequisiteNotMet, result.Kind);
        Assert.Empty(course.GetState().WaitlistedLearnerIds);
    }

    [Fact]
    public void Drop_WhenEnrolled_PromotesInFifoOrder()
    {
        var course = CreateCourse(capacity: 1);
        course.Enroll(Learner("learner-1"));
        course.Enroll(Learner("learner-2"));
        course.Enroll(Learner("learner-3"));

        var result = course.Drop("learner-1");
        var state = course.GetState();

        Assert.Equal(EnrollmentResultKind.Dropped, result.Kind);
        Assert.Contains("learner-2", state.EnrolledLearnerIds);
        Assert.Equal(new[] { "learner-3" }, state.WaitlistedLearnerIds);
    }

    [Fact]
    public void Drop_WhenMultipleSeatsOpen_PromotesMultipleWaitlistEntriesInFifoOrder()
    {
        var course = CreateCourse(capacity: 4);
        course.Enroll(Learner("learner-1"));
        course.Enroll(Learner("learner-2"));
        course.Enroll(Learner("learner-3"));
        course.Enroll(Learner("learner-4"));

        course.Enroll(Learner("learner-5"));
        course.Enroll(Learner("learner-6"));
        course.Enroll(Learner("learner-7"));

        course.Drop("learner-1");
        var stateAfterOneDrop = course.GetState();

        Assert.Equal(new[] { "learner-2", "learner-3", "learner-4", "learner-5" },
            stateAfterOneDrop.EnrolledLearnerIds);
        Assert.Equal(new[] { "learner-6", "learner-7" },
            stateAfterOneDrop.WaitlistedLearnerIds);

        course.Drop("learner-2");
        var finalState = course.GetState();

        Assert.Equal(
            new[] { "learner-3", "learner-4", "learner-5", "learner-6" },
            finalState.EnrolledLearnerIds);
        Assert.Equal(new[] { "learner-7" }, finalState.WaitlistedLearnerIds);
    }

    [Fact]
    public void Drop_WhenUnknownOrRepeated_ReturnsClearResultAndPreservesState()
    {
        var course = CreateCourse(capacity: 1);
        course.Enroll(Learner("learner-1"));
        course.Enroll(Learner("learner-2"));

        var unknown = course.Drop("unknown");
        var stateBeforeRepeatedDrop = course.GetState();
        var repeated = course.Drop("learner-1");
        var afterDrop = course.GetState();
        var repeatedAgain = course.Drop("learner-1");

        Assert.Equal(EnrollmentResultKind.NotEnrolled, unknown.Kind);
        Assert.Equal(EnrollmentResultKind.Dropped, repeated.Kind);
        Assert.Equal(EnrollmentResultKind.NotEnrolled, repeatedAgain.Kind);
        Assert.Equal(1, stateBeforeRepeatedDrop.EnrolledCount);
        Assert.Equal(1, afterDrop.EnrolledCount);
        Assert.Equal("learner-2", afterDrop.EnrolledLearnerIds.Single());
    }

    [Fact]
    public void Drop_WhenWaitlistLearnerHasNoPrerequisite_PreservesWaitlist()
    {
        var course = CreateCourse(capacity: 1);
        course.Enroll(Learner("learner-1"));

        // Ineligible learners are rejected before waitlisting, so none can be promoted.
        var ineligible = course.Enroll(new Learner("learner-2", "MATH101"));
        var result = course.Drop("learner-1");

        Assert.Equal(EnrollmentResultKind.PrerequisiteNotMet, ineligible.Kind);
        Assert.Equal(EnrollmentResultKind.Dropped, result.Kind);
        Assert.Empty(course.GetState().EnrolledLearnerIds);
        Assert.Empty(course.GetState().WaitlistedLearnerIds);
    }

    [Fact]
    public void InvalidRequests_DoNotCorruptState()
    {
        var course = CreateCourse(capacity: 1);
        var before = course.GetState();

        var nullLearner = course.Enroll(null);
        var blankDrop = course.Drop(" ");
        var after = course.GetState();

        Assert.Equal(EnrollmentResultKind.InvalidRequest, nullLearner.Kind);
        Assert.Equal(EnrollmentResultKind.InvalidRequest, blankDrop.Kind);
        Assert.Equal(before.OfferingId, after.OfferingId);
        Assert.Equal(before.Capacity, after.Capacity);
        Assert.Equal(before.EnrolledCount, after.EnrolledCount);
        Assert.Equal(before.AvailableSeats, after.AvailableSeats);
        Assert.Equal(before.EnrolledLearnerIds, after.EnrolledLearnerIds);
        Assert.Equal(before.WaitlistedLearnerIds, after.WaitlistedLearnerIds);
    }

    [Fact]
    public void Constructor_WhenCapacityNegative_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new CourseOffering("CS101-SECTION-A", -1));
    }

    [Fact]
    public void Enroll_WhenCapacityIsZero_WaitsWithoutOverCapacityEnrollment()
    {
        var course = CreateCourse(capacity: 0);

        var result = course.Enroll(Learner("learner-1"));
        var state = course.GetState();

        Assert.Equal(EnrollmentResultKind.Waitlisted, result.Kind);
        Assert.Equal(0, state.EnrolledCount);
        Assert.Equal(0, state.AvailableSeats);
        Assert.Equal(new[] { "learner-1" }, state.WaitlistedLearnerIds);
    }

    [Fact]
    public async Task ConcurrentEnrollment_NeverExceedsCapacity()
    {
        var course = CreateCourse(capacity: 5);
        var learners = Enumerable.Range(1, 100)
            .Select(index => Learner($"learner-{index}"))
            .ToArray();

        await Task.WhenAll(learners.Select(learner =>
            Task.Run(() => course.Enroll(learner))));

        var state = course.GetState();
        Assert.Equal(5, state.EnrolledCount);
        Assert.Equal(95, state.WaitlistedLearnerIds.Count);
        Assert.Equal(0, state.AvailableSeats);
    }

    [Fact]
    public void InvalidOfferingId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new CourseOffering(" ", 10));
    }

    private static CourseOffering CreateCourse(int capacity) =>
        new("CS101-SECTION-A", capacity);

    private static Learner Learner(string id) =>
        new(id, "CS101");
}
