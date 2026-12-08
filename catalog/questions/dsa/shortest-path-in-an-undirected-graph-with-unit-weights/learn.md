## Pattern

Shortest distances in an unweighted graph, measured from one source.

## Key insight

When every edge has the same length, the search that reaches vertices in layers finds each shortest distance the first time it reaches the vertex. Vertices can be finished in order of distance, so no later path can improve on them.

## Questions that lead there

1. Starting from vertex 0, what do you know after one edge? After two?
2. A vertex is reached twice. Which arrival should set its distance, and why?
3. In what order should vertices be visited so that the first arrival is the shortest?
4. What must you do with an edge written as `[u, v]` so both ends can reach each other?
5. What value should a vertex keep if the search never reaches it?

## Traps

- **Taking the first path found in depth.** Ask: "Does the first path you find to a vertex have to be the shortest?" Let them run `triangle-trap`.
- **Forgetting that an edge works both ways.** Ask whether vertex 0 can reach vertex 1 when the edge is written as 1 then 0. Let them run `reversed-trap`.
- **Reporting a distance for unreachable vertices.** Ask what an unreached vertex should show. Let them run `isolated-source`.

## Prerequisites

- Adjacency lists for an undirected graph.
- A queue, and first in, first out order.
- Why a search that visits by layers finds shortest paths when edges are equal.
