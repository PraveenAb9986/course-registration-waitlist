# Course Waitlist

A focused .NET 8 implementation of enrollment, dropping, and FIFO waitlist
promotion for one course offering.

## Prerequisite and waitlist assumptions

- A learner is eligible if they have completed `CS101`.
- Only eligible learners may join the waitlist.
- Ineligible learners receive `PrerequisiteNotMet` and are neither enrolled nor
  waitlisted. Therefore, an ineligible learner never reaches the front of the
  waitlist.
- Waitlisting and promotion preserve FIFO order.
- If a waitlisted learner is no longer eligible due to changed learner state,
  it remains in the queue and the promotion process scans for the next eligible
  learner.

## Requirements

- .NET 8 SDK
- Windows, Linux, or macOS

## Build and run

```powershell
dotnet restore CourseWaitlist.sln
dotnet build CourseWaitlist.sln
dotnet run --project src/CourseWaitlist/CourseWaitlist.csproj
```

## Run tests

```powershell
dotnet test CourseWaitlist.sln
```

The test project covers available capacity, full capacity, duplicate requests,
FIFO promotion, prerequisite failure, invalid and repeated drops, constructor
validation, and concurrent enrollment.

## Limitations

- State is held in memory and is lost when the process exits.
- The implementation models one fixed course offering and prerequisite.
- The console project does not expose HTTP or database interfaces.
- Distribution across multiple processes requires an external persistence and
  synchronization mechanism, which is outside the assessment scope.

