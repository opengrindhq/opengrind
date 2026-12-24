## Pattern

Many yes-or-no questions about who reaches whom in a graph. Work out every pair once in a table, letting each node take a turn as the middle stop. This is the transitive closure, filled by Warshall's algorithm.

## Key insight

If course `u` reaches a middle stop, and the stop reaches `v`, then `u` reaches `v`. Give every course one turn as the stop, and each longer chain is joined from two halves the table already holds.

## Questions that lead there

1. Show `question`. Course 0 and course 4 are in no pair together. Must 0 still come before 4? How can you tell?
2. How would you answer one query with no cleverness at all? Show `walks`, then step through it.
3. Two of those walks start at course 3. What had the first already seen that the second walked again to find?
4. There can be 10,000 queries. How many different pairs do 100 courses make?
5. So what could we work out once, before looking at any query? What do we already know about it from the input?
6. Say course 1 reaches 2, and 2 reaches 4. Which pair does that prove? Show `turns` at its start.
7. Let one course at a time be the stop. Which cells say who reaches it, and which say who it reaches? Step through `turns`.
8. On course 2's turn, 0 reaches 4 through two middle courses. Why was joining two halves enough?
9. What if we pick the pair first and then try every stop for it? Show `too-early`, then step through it.

## Traps

- **Checking only the listed pairs.** Ask: "Course 0 comes before 1, and 1 before 2. What about 0 and 2?" Let them run `chain-of-four`.
- **Answering true when the courses are linked in either order.** Ask: "The chain runs from 3 to 0. Must 0 come before 3?" Let them run `chain-reversed`.
- **Putting the middle stop in the innermost loop.** Ask: "When you try the pair 0 and 1, do you know 0 and 2 yet?" Let them run `jumbled-chain`.
- **Keeping the seen marks from one query to the next.** Ask: "Course 2 was marked by the first walk. Can the walk from 1 still go through it?" Let them run `chain-of-four`.

## Prerequisites

- Graphs as nodes and arrows, and a walk with a stack that marks what it has seen.
- A table with a row and a column for each node.
- Nested loops.
