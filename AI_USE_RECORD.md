# AI Prompt and Use Record

## Engineering activities

### Prompt 1

Prompt: "Use the assessment requirements to propose a minimal .NET design for
course enrollment, waitlisting, dropping, and promotion. Identify edge cases,
invariants, and the test cases needed."

Response summary: Proposed a course service with enrolled and waitlist state,
a fixed prerequisite, typed operation results, a lock around state transitions,
and focused xUnit tests. It also identified duplicate requests, repeated drops,
FIFO promotion, prerequisite failure, and concurrent capacity as high-risk cases.

Suggestion status: Accepted with edits.

- Accepted the split between `CourseOffering`, `Learner`, typed results, and
  focused tests.
- Edited the waitlist assumption to reject ineligible learners before
  waitlisting rather than building a configurable policy engine.
- Added explicit invalid-request results and a read-only state snapshot.
- Rejected a database/API design as outside the bounded scope.

Files informed: `src/CourseWaitlist/`, `tests/CourseWaitlist.Tests/`,
`DESIGN.md`, and `README.md`.

Verification:

- Independently ran `dotnet test CourseWaitlist.sln`.
- Added and ran tests for state invariants and concurrent enrollment.
- Reviewed the drop/promotion loop and corrected an earlier issue where entries
  after the first retained waitlist entry could be dropped from queue state.

### Prompt 2

Prompt: "Review the implementation for capacity violations, duplicate state,
FIFO ordering, repeated drops, and state corruption under concurrency."

Response summary: Recommended tests covering simultaneous enrollment and
verification of exact counts, plus explicit constructor and invalid-input checks.

Suggestion status: Accepted.

Files informed: `CourseOfferingTests.cs`.

Verification: The concurrent test launches 100 enrollment calls against
capacity 5 and asserts exactly 5 enrolled, 95 waitlisted, and 0 available seats.
The suite was rerun after implementation review.

### Post-review verification

The implementation was additionally checked against the following reviewer
feedback:

- The invalid-request test was changed to assert individual state fields and
  list contents rather than record equality across newly allocated arrays.
- A test was added for multiple seats opening across successive drops, verifying
  FIFO promotion and correct remaining waitlist order.
- `dotnet test CourseWaitlist.sln --configuration Release` and
  `dotnet build CourseWaitlist.sln --configuration Release` were run locally.

