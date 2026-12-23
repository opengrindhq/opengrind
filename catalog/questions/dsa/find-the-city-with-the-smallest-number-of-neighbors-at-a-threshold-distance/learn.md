## Pattern

All-pairs shortest paths, built in one table by allowing one more city as a stop at a time. This is Floyd-Warshall. A simple count over the finished table then gives the answer.

## Key insight

Who is close depends on the shortest trip, and that trip may stop at other cities. When city `k` is allowed as a stop, a trip through it is a way to `k` plus a way on from `k`. Both are already in the table, so each pair needs one sum.

## Questions that lead there

1. Show `question`. Which cities are close to city 1? Does it matter that only one road touches it?
2. Look at cities 2 and 3. Is the road between them the shortest trip?
3. How would you find every shortest trip from one city? How many roads can such a trip have at most?
4. Show `city-by-city`, then step through it. What does each new search keep from the one before?
5. Suppose one table held every pair. With no stops allowed, what would be in it?
6. Now allow stops at city 0 only. Which pair gets shorter, and which two cells do you add?
7. Show `turns`, then step through it. How many stops does the new trip from city 1 to city 3 have, and how many sums did it take?
8. Which of the three loops must be the outermost?
9. Once the table is finished, how do you count the close cities? Show `count-close`, then step through it.
10. When two cities have the same count, which one do you return?

## Traps

- **Counting roads only.** Ask: "Can city 1 get to city 0 with no road between them?" Let them run `example-1`.
- **Treating every road as one step.** Ask: "Is a road of length 6 close when the limit is 2?" Let them run `hops-trap`.
- **Ties.** Ask: "Which of the tied cities does the question return?" Let them run `tie-path`.
- **One-way roads.** Ask: "Can city 2 reach city 0 along the road between them?" Let them run `one-way`.
- **The stop in the innermost loop.** Ask: "When you try the pair 0 and 2, do you know the way from 0 to 3 yet?" Let them run `stop-order`.

## Prerequisites

- Graphs as lists of roads, with a length on each road.
- Two-dimensional lists, and which index is the row.
- Nested loops, and saying what each loop variable stands for.
