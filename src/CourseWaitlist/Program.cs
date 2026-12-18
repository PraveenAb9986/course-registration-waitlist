using CourseWaitlist;

var course = new CourseOffering("CS101-SECTION-A", capacity: 2);

var learners = new[]
{
    new Learner("learner-1", "CS101"),
    new Learner("learner-2", "CS101"),
    new Learner("learner-3", "CS101")
};

foreach (var learner in learners)
{
    var result = course.Enroll(learner);
    Console.WriteLine(result.Message);
}

Console.WriteLine(course.Drop("learner-1").Message);
var state = course.GetState();
Console.WriteLine(
    $"Offering {state.OfferingId}: {state.EnrolledCount}/{state.Capacity} enrolled, " +
    $"{state.AvailableSeats} seat(s) available.");
