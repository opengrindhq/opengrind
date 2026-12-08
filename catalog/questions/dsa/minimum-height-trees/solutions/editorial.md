## Measure every root

Try each node as the root. For that root, a breadth-first search gives the distance to every other node, and the largest distance is the height. Find the smallest height over all roots, then return every node that achieves it.

This is correct and easy to check. But there are n roots and each search visits up to n nodes, so the time is O(n²). With 20,000 nodes that is hundreds of millions of steps, far too many.

## Peel the leaves in layers

A leaf is a node with one link. Picture the tree as a shape that is pulled in from its outside edges. Each round, every current leaf is removed at once. Every branch gets one link shorter, and the nodes that remain are the ones with the most even reach in every direction.

Keep peeling while more than two nodes remain. When one or two nodes are left, those are the best roots. Every node is removed once, so the time is O(n) and the space is O(n).

Why the centre? The longest path in the tree has two ends, and every round takes one node off each end. The nodes that survive the most rounds sit at the middle of that path, and rooting there makes both ends equally deep.

On the first example, `n = 5` with links `[0, 1], [1, 2], [2, 3], [1, 4]`:

| Round | Leaves removed | Nodes left |
|---|---|---|
| 0 | none | 5 |
| 1 | 0, 3, 4 | 2 (nodes 1 and 2) |

Two nodes remain, so the answer is `[1, 2]`.
