## Pattern

Three shortest-path searches, one of them on the edges turned round, then the lowest total over every node where two routes can join.

## Key insight

The two routes come together at some node and can share one route from there. For a node `v`, the lowest cost is the cheapest way from `src1` to `v`, plus from `src2` to `v`, plus from `v` to `dest`.

## Questions that lead there

1. Show `question`. What is the cheapest route from `src1` alone? And from `src2` alone?
2. If both routes use the same edge, how often do we pay for it?
3. Show `share` up to the separate routes. Is their total the lowest possible? Then show the joined routes.
4. Once the two routes meet, is there any reason for them to part again?
5. Say we know the node where they join. Which three costs do we need?
6. How would you find the cost from one start to every node, with no cleverness at all? Show `sweeps`, then step through it.
7. Why did the first search need several sweeps? How many could a long chain need?
8. All weights are positive. Which waiting node's cost can never fall again?
9. We need the cost from every node to `dest`. How can one search find them all? Show `three-searches`, then step through it.
10. We don't know where the routes join. What do we do? Show `meet`, then step through it.
11. What does the total at `dest` itself stand for?

## Traps

- **Adding the two cheapest routes.** A shared edge is paid for twice. Ask: "How often does the last edge count?" Let them run `meet-in-middle`.
- **Searching from dest along the real edges.** That measures the way out of dest, not into it. Let them run `reverse-trap`.
- **Keeping only the last of several edges between two nodes.** A cheaper one may be lost. Let them run `parallel-edges`.
- **Adding costs in 32 bits.** Ask how large a route of 99,999 edges can get. Let them run `large-chain`.

## Prerequisites

- Graphs stored as a list of edges out of each node.
- Shortest paths with positive weights: Dijkstra's algorithm with a heap.
