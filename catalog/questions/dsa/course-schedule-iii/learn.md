## Pattern

Pick items in a fixed order, and keep a pool of what you have taken so far. When the pool stops fitting, give up the item that frees the most room.

## Key insight

Courses sorted by last day can be taken in that order without losing anything. If a late course makes the schedule overrun, the longest course taken so far is the one to give up: it frees the most time, and the courses you keep still meet their last days.

## Questions that lead there

1. If you could only take one course, which one would you pick?
2. Sort the courses by something. Does that order ever let a late course slip through?
3. Take a course that makes you late. What would you have to give up to fix it?
4. Which of the courses you have taken would free the most time?
5. How do you find that course quickly, every time you need one?

## Traps

- **Taking the shortest courses first.** Ask whether a short course can make another one late. Let them run `short-first-trap`.
- **Never giving up a course.** Ask what a long course taken early costs the ones after it. Let them run `deadline-order-trap`.
- **Rejecting a course that ends exactly on its last day.** Ask whether finishing on the last day counts. Let them run `single-fits`.

## Prerequisites

- Sorting a list of pairs by one field.
- Heaps: adding a value and taking out the largest or smallest.
- Saying why a greedy choice is safe, at least informally.
