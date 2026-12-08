## Give every node a diagonal number

The root is on diagonal 0. A right child gets the same number as its parent, and a left child gets one more. Nodes that share a number sit on the same diagonal. The answer lists the diagonals from the lowest number to the highest.

## Breadth-first search with buckets

Walk the tree level by level with a queue of (node, diagonal) pairs. When a node comes off the queue, append its value to the bucket for its diagonal. The walk goes level by level and left to right, so each bucket fills from top to bottom, and nodes at the same depth come out from left to right. No sorting inside a bucket is needed.

At the end, read the buckets in order of diagonal number and join them.

Complexity: each node is visited once, so the walk costs O(n). Sorting the distinct diagonal numbers costs O(n log n) in the worst case, and that dominates. The space is O(n) for the queue and the buckets.

Walkthrough on the first example, `[8, 3, 10, 1, 6, null, 14, null, null, 4, 7, 13]`. The queue visits the nodes in this order, with their diagonals: 8 (0), 3 (1), 10 (0), 1 (2), 6 (1), 14 (0), 4 (2), 7 (1), 13 (1). The buckets are:

- diagonal 0: 8, 10, 14
- diagonal 1: 3, 6, 7, 13
- diagonal 2: 1, 4

Joined in order, the answer is 8 10 14 3 6 7 13 1 4.
