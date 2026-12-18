# Design Specification

## Service boundary

`CourseOffering` is the service boundary. It owns the state for exactly one
offering and exposes `Enroll`, `Drop`, and `GetState`. `Learner` contains the
learner id and completed prerequisites. `EnrollmentResult` is a typed operation
result; it separates outcome categories from the state data.

This is an in-memory console prototype. It is intentionally not a web API,
database-backed system, or configurable policy engine.

## Data model

- `OfferingId`: identifies the one course offering.
- `Capacity`: maximum enrolled learners.
- `_enrolledLearnerIds`: the enrolled learner id set.
- `_waitlistedLearners`: waitlist entries keyed by learner id.
- `_waitlistOrder`: ordered learner ids for FIFO promotion.

Case-insensitive learner ids prevent duplicate registrations that differ only
by letter casing.

## Enrollment invariants

The state-changing operations use a private lock:

- Enrolled count never exceeds capacity.
- A learner appears in at most one of enrolled or waitlisted state.
- An enrolled learner cannot be waitlisted.
- Waitlist ids are unique.
- Dropping an unknown or already-dropped learner changes no state.

Enrollment checks an existing enrollment first, then duplicate waitlist state,
then prerequisite eligibility, and finally seat availability.

## Waitlist and promotion rule

The fixed prerequisite is `CS101`. Eligible learners join in FIFO order only
when the course is full. Ineligible learners are not admitted to the waitlist.

When a drop removes an enrolled learner, the service opens one seat and scans
the waitlist from the oldest entry:

1. Promote the earliest currently eligible learner.
2. Continue until no seat remains or the queue is exhausted.
3. Retain currently ineligible entries in relative FIFO order and continue
   scanning.

For this immutable prototype, learner eligibility does not normally change after
waitlist admission. The recheck still provides a consistent policy if learner
state is supplied by an implementation that supports updates.

## Concurrency and persistence

Every public operation that reads or changes state is synchronized. Capacity
and waitlist changes are therefore atomic within one `CourseOffering` instance.
The lock is sufficient for concurrent calls within the process.

State is in memory only and is lost when the process exits. No persistence or
distribution is added because the assessment does not require it.

## Tradeoffs

- A fixed `CS101` prerequisite is intentionally simple.
- No external identity or persistence is modeled.
- State snapshots sort enrolled ids only for deterministic output.
- Waitlist order is insertion order, not priority order.

