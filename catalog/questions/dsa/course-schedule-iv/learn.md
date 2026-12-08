## Pattern

Prerequisites form a graph with no cycles. Answer many questions about reachability by building the answer for every pair once, instead of walking the graph for each question.

## Key insight

A chain of prerequisites is a path in the graph. If course `u` reaches a middle course `m`, and `m` reaches `v`, then `u` reaches `v`. Trying each course in turn as the middle stop finds every chain, so one table answers every query.

## Questions that lead there

1. If there is a chain from 0 to 3 through 1 and 2, which pairs of courses does that chain already prove?
2. Does a query about 0 and 3 depend on whether 0 and 3 are listed directly?
3. If you answer each query by walking from its first course, how many walks does 10,000 queries make?
4. Could the same walks be shared? What do you need to remember about each course?
5. Suppose you have tried courses 0 to 2 as middle stops. Which pairs are now known? What changes when course 3 becomes a stop?
6. Once every pair is known, what does one query cost?

## Traps

- **Checking only direct prerequisites.** Ask: "Must course 0 come before course 3 in this chain?" Let them run `chain-of-four`.
- **Reading a pair in either order.** Ask: "Does a link from 3 to 0 say anything about 0 and 3?" Let them run `chain-reversed`.
- **Putting the middle stop in the innermost loop.** Ask: "When you reach the pair 0 and 1, is the pair 0 and 2 already marked?" Let them run `jumbled-order`.

## Prerequisites

- Graphs as lists of arrows, and walking them with a stack or a queue.
- Topological order, and why a prerequisite graph with no cycles has a valid order.
- Nested loops over a table of pairs.
