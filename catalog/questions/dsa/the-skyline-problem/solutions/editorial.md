## Check every edge against every building

The outline can only change where a building starts or ends. Collect those edges in order. At each one, look through all the buildings for the tallest one standing there, and record a point when the height differs from the last point. This is correct, but with 10,000 buildings there are up to 20,000 edges, each checked against every building: O(n²) time, O(n) space.

## Sweep the edges with a max-heap

Sort all the starts and ends together, then move from left to right. Keep the standing buildings in a max-heap ordered by height, each stored with its right edge. At each edge:

1. Pop buildings from the top while their right edge is at or before this x. They have ended.
2. If this edge is a start, push its building.
3. The top is the tallest building still standing. Record a point only if its height differs from the last point.

Ended buildings that are not at the top stay in the heap until they surface, which is fine: step 1 removes them then. O(n log n) time, O(n) space.

On `[[1, 4, 3], [2, 6, 5], [5, 8, 2]]`:

| Edge x | Event | Top height | Recorded |
|---|---|---|---|
| 1 | start, height 3 | 3 | [1, 3] |
| 2 | start, height 5 | 5 | [2, 5] |
| 4 | end of the height-3 block | 5 | nothing |
| 5 | start, height 2 | 5 | nothing |
| 6 | end of the height-5 block | 2 | [6, 2] |
| 8 | end of the height-2 block | 0 | [8, 0] |

The result is `[[1, 3], [2, 5], [6, 2], [8, 0]]`.
