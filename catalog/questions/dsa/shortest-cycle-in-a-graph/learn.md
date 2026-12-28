## Pattern

Breadth-first search from every vertex, where an edge between two vertices already reached measures a cycle.

## Key insight

When an edge joins two vertices the search has already reached, the two routes to them and that edge make a round trip. Its length is the two distances plus 1. It is never less than the shortest cycle, and it is exactly right when the start is on that cycle. So search from every vertex and keep the smallest.

## Questions that lead there

1. Show `question`. Which cycles can you see, and how many edges does each have?
2. Could we follow every route until it comes home? How many routes might there be?
3. Search from one vertex, nearest first. What does each vertex's distance tell you?
4. An edge leads to a vertex that already has a distance. What are the two ways that can happen? Show `one-search`, and step to the red edge.
5. How long is the round trip through that edge?
6. The triangle has 3 edges. Why did this search say 7? Step to the end.
7. From which starts would the two routes share nothing?
8. We don't know which vertices those are. What can we do? Show `every-start`, then step through it.
9. Can any start measure less than the shortest cycle?
10. How many searches are there, and what does each one cost?

## Traps

- **Searching from one vertex only.** Ask: "Vertex 0 is one edge away from the triangle. What length does its search find?" Let them run `tail-then-triangle`.
- **Counting the edge we came in on.** Ask: "You stand on 1 and look back at 0, where you came from. Is that a cycle?" Let them run `plain-path`.
- **Forgetting the edge that joins the two routes.** Ask: "In a triangle, both neighbours are at distance 1. Is 1 + 1 the whole trip?" Let them run `triangle`.
- **Keeping the distances from the last search.** Ask: "The second search begins. Which vertices has it reached?" Let them run `four-square`.
- **Searching only once in each piece of the graph.** Ask: "Does one start in a piece measure every cycle in it?" Let them run `example-2`.
- **Walking as deep as possible, and subtracting depths.** Ask: "A deep walk goes 0, 2, 1, 3, 4, so vertex 4 is at depth 4. But 0 and 4 share an edge. How far apart are they really?" Let them run `cycles-share-an-edge`.

## Prerequisites

- Breadth-first search with a queue.
- Neighbour lists for a graph.
