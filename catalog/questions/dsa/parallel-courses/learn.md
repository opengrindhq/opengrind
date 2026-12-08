## Pattern

Repeatedly take the items with nothing left to wait for, counting the rounds. This is a topological sort done in layers.

## Key insight

A course can be taken in the first semester where all its prerequisites are finished. Each round of "take all that are free, then unlock what they free" is one semester, so the number of rounds is the answer. Courses that are never free form a loop, and the answer is -1.

## Questions that lead there

1. Which courses could be taken in the first semester?
2. Once those are finished, which courses open up?
3. Can two courses with no prerequisites be taken in the same semester? Let them think about `spread`.
4. What happens to a course that waits on another course that waits on it?
5. How do you know whether every course was taken by the end?
6. Why is the number of rounds the same as the number of semesters?

## Traps

- **Counting one course per semester.** Ask: "Can two courses with no prerequisites share a semester?" Let them run `spread`.
- **Forgetting the loop.** Ask: "Are the courses that wait on each other ever taken?" Let them run `cycle-and-free`.
- **Unlocking a course in the same round as its prerequisite.** Ask: "Can a course be taken in the semester where its prerequisite is taken?" Let them run `chain-five`.

## Prerequisites

- Graphs as lists of edges and in-counts.
- A queue or a list of items ready to process.
- Counting, and checking that every item was processed.
