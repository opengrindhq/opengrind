## Pattern

A graph with one special node that every edge touches. The task is to find that node from the edge list alone.

## Key insight

In a star every edge touches the center, and any two edges meet there. So two edges already name the answer, and the rest of the list is not needed.

## Questions that lead there

- Which node is in every edge?
- If you look at only one edge, what can you tell about its two ends?
- What do two edges have in common?

## Traps

- Returning the first end of the first edge assumes the center is always listed first. It fails on `reversed-edges`.
- Comparing the two edges only end to end in the same position misses a center that is first in one edge and second in the other. It fails on `mixed-positions`.

## Prerequisites

- Graph vocabulary: nodes, edges, and the degree of a node.
- Counting with a hash map.
