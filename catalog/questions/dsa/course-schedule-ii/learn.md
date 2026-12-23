## Pattern

Topological sort: keep taking whatever waits on nothing, and write down the order you took it in.

## Key insight

Count what each course still waits on. Taking a course lowers the count of only the courses that need it. A course is free when its count reaches zero. If some are never free, each waits on another one left, so there is a loop.

## Questions that lead there

1. Show `question`. Which courses could go first, and how can you tell from the arrows?
2. What must be true about a course before you can take it?
3. How would you build an order with no cleverness at all? Show `passes`, then step through it. Before each step, ask which courses the pass can take.
4. Look at the last column of that table. What work is done again? How many passes would it take if course 0 needs 1, 1 needs 2, and so on?
5. When you take one course, which other courses could become free? Which ones can't have changed?
6. What is the least you must remember about each course to know when it is free?
7. Show `take`, then step through it. Before each step, ask which counts drop and who joins the queue.
8. Why is course 3 not free after course 4 is taken?
9. What happens when two courses need each other? Show `stuck`, then step through it.
10. At the end of `stuck`, the order holds three courses. What should the code return, and how does it know?

## Traps

- **Returning the partial order.** Ask: "What comes back when some courses never get taken?" Let them run `free-course-then-loop`.
- **Reading a pair backwards.** Ask: "In `[a, b]`, which course is finished first?" Let them run `chain-with-gap`.
- **Forgetting courses in no pair.** Ask: "Where do courses that no pair mentions come from?" Let them run `no-prerequisites`.
- **Queuing a course every time its count drops, not only at zero.** Ask: "Course 3 needs both 4 and 5. Is one of them enough?" Let them run `example-4`.

## Prerequisites

- Graphs with arrows, stored as a list of neighbours for each node.
- A queue: add at the back, take from the front.
