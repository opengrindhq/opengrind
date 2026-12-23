## Pattern

Topological order, then one pass that relaxes each vertex's outgoing edges.

## Key insight

Take the vertices in an order where every edge points forward. When a vertex's turn comes, every edge into it has been tried, so its distance is final. Each edge then needs only one try.

## Questions that lead there

1. Show `question`. How many ways lead from vertex 0 to vertex 1? Which one is shorter?
2. Suppose you write down the best distance known for each vertex. When does an edge let you lower one?
3. Is trying every edge once enough? Show `passes`, then step through it. Why does vertex 1 change twice?
4. Which tries were wasted? When would you like to try an edge?
5. Would taking the vertices by number work? Show `by-number`, then step through it.
6. Which vertices must vertex 1 wait for? So what must be true of the order?
7. Which vertex can go first, and which ones after it? Show `line-up`, then step through it.
8. Now show `settle` and take the first step. Can vertex 1's distance of 9 still change? Why?
9. Step on to vertex 4. What does its distance of -1 tell you, and what should you do with its edges?
10. When vertex 1's turn comes, why can nothing lower its distance any more?

## Traps

- **Counting edges.** Ask whether the shortest route is always the one with the fewest edges. Let them run `weights-trap`.
- **Going by vertex number.** Ask what happens when an edge points from a larger number to a smaller one. Let them run `ordered-chain`.
- **Passing on -1.** Ask what a vertex with no route from vertex 0 should do with its edges. Let them run `example-4`.
- **Two edges between the same pair.** Ask which of the two should win, and what each does to the count of edges in. Let them run `parallel-routes`.

## Prerequisites

- Graphs given as lists of outgoing edges.
- A queue.
