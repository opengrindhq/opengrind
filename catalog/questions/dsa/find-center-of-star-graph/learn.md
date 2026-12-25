## Pattern

Use what the input promises. In a star graph every edge touches the center, so a few edges can settle the answer without reading them all.

## Key insight

The center is on every edge. So the first edge leaves only its two ends, and the second edge says which of the two is the center.

## Questions that lead there

1. Show `question`. Which node is the center, and how did you tell from the drawing?
2. How would you test one node using only the list of edges? Show `test-each`, then step through it.
3. How many times does that read the same edges? What about 100,000 nodes?
4. If you read just one edge, whose counts change? Show `count-ends`, then step through it.
5. How many edges touch a leaf? How many touch the center?
6. Do you need the full counts? Look at the first edge alone. Which nodes could still be the center?
7. What would tell you which of those two it is? Show `two-edges`, then step through it.
8. What if the first end is not on the second edge? Show `other-end`, then step through it.
9. How many edges does this read when there are 100,000 nodes?

## Traps

- **Returning the first end of the first edge.** Ask: "Which end of an edge is the center written at?" Let them run `reversed-edges`.
- **Comparing only first end with first end.** Ask: "Could the center be first in one edge and second in the next?" Let them run `mixed-positions`.
- **Counting only the first end of each edge.** Ask how many nodes one edge touches. Let them run `reversed-edges`.
- **Expecting n edges at the center instead of n - 1.** Ask whether the center has an edge to itself. Let them run `three-nodes`.

## Prerequisites

- Graph words: node, edge, and the degree of a node.
- Counting with a hash map.
