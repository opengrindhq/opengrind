## Pattern

A set of nodes joined by links, and the question is whether the links make one tree with no loops.

## Key insight

A tree on n nodes has exactly n - 1 links, no loops, and one piece. An edge that joins two nodes already in one piece closes a loop. With the count right and no loops, one piece is guaranteed.

## Questions that lead there

1. How many edges does a tree on n nodes have? Is that count enough by itself?
2. Can a graph have the right number of edges and still be cut in two?
3. How can you tell, as you read an edge, that it closes a loop?
4. How would you keep track of which nodes are already joined?

## Traps

- **Trusting the edge count.** A loop plus a cut-off node has the right count. Let them run `edge-count-trap`.
- **Only checking reachability.** Every node can be reached through a loop. Let them run `connected-cycle-trap`.

## Prerequisites

- Walking a graph with a search.
- Keeping a label for each group, and merging two groups.
