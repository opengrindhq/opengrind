## Pattern

Shortest paths between all pairs of vertices, built in one table by allowing one more vertex as a stop at a time. This is Floyd-Warshall. Each query then reads one cell.

## Key insight

When vertex `k` is allowed as a stop, a path through it is a way to `k` plus a way on from `k`. Both costs are already in the table, so each cell needs one sum. After every vertex has had its turn, no cheaper path is left to find.

## Questions that lead there

1. Show `question`. Is the edge between 1 and 4 the cheapest path between them?
2. How would you answer one query with no cleverness? What does that cost for 100,000 queries?
3. With 100 vertices, how many different queries are there?
4. Suppose one table held a cost for every start and end. With no stops allowed, what goes in each cell?
5. Now allow stops at vertex 1 only. Which cells get cheaper, and which two costs do you add?
6. Show `turns`, then step through it. How many stops does the new path from 1 to 4 have, and how many sums did it take?
7. On the last turn nothing changes. Why is the table finished?
8. Which of the three loops must be the outermost?
9. How do you answer a query now? Show `lookups`, then step through it. What does infinity turn into?
10. What would go wrong if each edge were written in one cell only? Show `one-way`, then step through it.

## Traps

- **Edges written one way.** Ask: "The edge is listed as 2 and 1. Can you walk it from 1 to 2?" Let them run `reverse-only-edge`.
- **The last edge wins.** Ask: "Vertices 1 and 2 share three edges. Which weight goes in the table?" Let them run `parallel-edges`.
- **No 0 from a vertex to itself.** Ask: "What does a path from 5 to 5 cost, if 5 has no edges?" Let them run `example-2`.
- **Infinity returned as it is.** Ask: "What should the answer be when there is no path?" Let them run `no-path-pairs`.
- **The stop in the innermost loop.** Ask: "On a chain 1, 4, 3, 2, what do you know about 4 to 2 when you try 1 to 2?" Have them walk it by hand with weights of 1: the answer is 3, but the code gives -1. Then let them run `random-big`, since the small tests don't catch it.

## Prerequisites

- Graphs as lists of edges, with a weight on each edge.
- Two-dimensional lists, and which index is the row.
- Nested loops, and saying what each loop variable stands for.
