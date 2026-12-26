## Pattern

Topological order, then one pass that keeps the longest distance to each vertex.

## Key insight

Take the vertices in an order where every edge points forward. When a vertex's turn comes, every edge into it has made its offer, so its longest distance is final. One pass is enough.

## Questions that lead there

1. Show `question`. How many paths lead from vertex 2 to vertex 5? Which one counts?
2. Could you follow every path? What happens to their number when forks keep joining up again?
3. Would a breadth-first search do? Show `first-route`, then step through it. When does vertex 5 get its distance, and what comes too late?
4. If you knew the longest distance to vertices 2, 1 and 0, how would you get the one for vertex 5?
5. So which vertices must vertex 5 wait for? What must be true of the order?
6. Which vertices can go first, and which ones after them? Show `line-up`, then step through it.
7. The source can't reach vertices 3 and 6. Why do they still need a turn?
8. Now show `carry` and take the first step. Is vertex 5's distance of 1 final? Why not?
9. Step on to vertex 3. What does its -1 tell you, and what should it offer?
10. Vertex 0 offers vertex 5 a route of 2 edges. What should vertex 5 do with it?

## Traps

- **Keeping the first route found.** Ask which route reaches a vertex first in a breadth-first search. Let them run `diamond-shortcut`.
- **Following one edge at a time.** Ask what happens when the first edge leads to a dead end. Let them run `first-edge-trap`.
- **Passing on -1.** Ask what a vertex the source can't reach should offer its neighbours. Let them run `example-2`.
- **Overwriting instead of keeping the larger.** Ask whether the last offer is always the best one. Let them run `example-4`.
- **Starting the queue with the source alone.** Ask what a vertex does when it waits on one that never gets a turn. Let them run `waits-on-unreached`.
- **Counting vertices.** Ask whether the distance counts the stops or the moves between them. Let them run `two-vertices-edge`.

## Prerequisites

- Graphs given as lists of outgoing edges.
- A queue, and a simple breadth-first search.
