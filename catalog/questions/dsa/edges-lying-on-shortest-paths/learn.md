## Pattern

Shortest distances from both ends of a route, then one check for each edge.

## Key insight

A route that crosses an edge is three parts: the way to it, the edge, and the way on. The edge is on a shortest route exactly when the shortest way in, its weight and the shortest way on add up to the best total. Edges go both ways, so one search from the last node gives every way on.

## Questions that lead there

1. Show `question`. Which routes from the start to the last node are the shortest? Which edges do they use?
2. How would you solve it with no cleverness at all? Show `every-route`, then step through it.
3. What must happen to the marks when a lighter route turns up? And when a route ties?
4. How many routes are there when the graph is a chain of 30 diamonds?
5. Forget routes. Pick one edge, from `a` to `b`. What are the parts of a route that crosses it?
6. How short can each part be? When does the sum prove the edge is on a shortest route?
7. One search from node 0 gives every distance from the start. What would give every distance to the end? Remember that an edge costs the same both ways.
8. Show `two-searches`, then step through it. What does each row hold?
9. Now check one edge with just those two rows. Show `edge-check`, then step through it.
10. In the fourth row, why does only the reversed total match?
11. What are the distances when no route reaches the last node?

## Traps

- **Checking one direction only.** Ask: "Could a route cross this edge the other way?" Let them run `reversed-listing`.
- **Searching from node 0 only.** An edge on the shortest way to its own end may lead nowhere useful. Let them run `dead-end-branch`.
- **Not handling a last node that can't be reached.** Infinity plus anything equals infinity, so edges look like a match. Let them run `unreachable-end`.
- **Following one shortest route back from the end.** It misses the edges of a tied route. Let them run `equal-diamond`.
- **32-bit totals.** A route can weigh about 5 billion. Ask for the largest total before they pick a type in Java or C++.

## Prerequisites

- Dijkstra's algorithm with a heap, and why the nearest waiting node is final.
- Storing an undirected graph as a list of neighbours for each node.
