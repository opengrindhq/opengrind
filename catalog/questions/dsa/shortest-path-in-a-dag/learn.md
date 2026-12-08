## Pattern

One pass over the vertices in an order where every edge points forward, relaxing each vertex's outgoing edges.

## Key insight

Once every edge into a vertex has come from a vertex already settled, that vertex's distance cannot change. So the order makes each distance final the moment it is used.

## Questions that lead there

1. If you had a route to a vertex by fewer edges, does that make it the shortest by weight?
2. Take a vertex with two edges into it. Which one must you wait for before you can trust the smaller total?
3. Is there an order of the vertices in which every edge points forward? How would you find one?
4. Once a vertex is taken from that order, what do you know about its distance?
5. What should happen to a vertex that no route from vertex 0 reaches?

## Traps

- **Counting edges.** Ask whether the shortest route is always the one with the fewest edges. Let them run `weights-trap`.
- **Going by vertex number.** Ask what happens when an edge points from a larger number to a smaller one. Let them run `ordered-chain`.
- **Two edges between the same pair.** Ask which of the two routes should win. Let them run `parallel-routes`.

## Prerequisites

- Adjacency lists and in-degrees.
- Relaxing an edge: keeping the smaller total at its end.
