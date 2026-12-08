## Pattern

Repeatedly take anything that is ready. A course is ready when nothing it needs is still left.

## Key insight

Keep a count of unfinished prerequisites for each course. A course is ready when its count is zero. Taking a course lowers the count of every course that waits on it. If the count of some course never reaches zero, that course is part of a loop.

## Questions that lead there

1. What must be true about a course before you can take it?
2. Which courses can you take first, with nothing done yet?
3. When you finish one course, which other courses change status?
4. How would you know the course you just unlocked is ready?
5. What is left over at the end if some courses were never taken?
6. So what should the answer be in that case?

## Traps

- **Returning the partial order.** Ask: "What comes back when some courses never get taken?" Let them run `free-course-then-loop`.
- **Backwards pairs.** Ask: "In `[a, b]`, which course is finished first?" Let them run `chain-with-gap`.
- **Forgetting free courses.** Ask: "Where does the first course come from?" Let them run `no-prerequisites`.
- **Two courses that need each other.** Ask what the loop does to the count. Let them run `two-way-loop`.

## Prerequisites

- Lists and adjacency lists.
- A queue, and a single pass over the pairs.
- Counting, and what a count of zero means.
