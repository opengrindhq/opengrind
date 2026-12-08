## Pattern

Connected components decomposition with combinatorial pair counting.

## Key insight

Unreachable pairs are pairs of vertices that belong to different connected components. Decompose the graph into its connected components in linear time. For each component of size `s`, multiply `s` by the number of unvisited nodes remaining outside the component, accumulating unreachable pairs without redundant graph searches.

## Questions that lead there

1. Under what condition can two nodes in an undirected graph reach each other?
2. If a connected component has `s` vertices, how many vertices in the graph are unreachable from them?
3. How can you find all connected components and their sizes in linear time?
4. How do you count pairs between different components without double-counting?
5. What happens to vertices that have no incident edges?

## Traps

- **Ignoring vertices with zero edges.** Only traversing vertices that appear in the edge list misses isolated vertices of size 1. Let them run `trap-isolated-nodes`.
- **Double-counting pairs across components.** Summing `s * (n - s)` over all components counts each cross-component pair twice. Let them run `all-isolated`.

## Prerequisites

- Breadth-first search, depth-first search, or disjoint-set union.
- Basic counting principles.
- 64-bit integer arithmetic.
