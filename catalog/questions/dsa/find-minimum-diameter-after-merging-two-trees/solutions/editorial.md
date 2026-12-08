## Try every join and measure it

Join every node of the first tree to every node of the second, and for each choice find the diameter of the combined tree. Measuring a tree's diameter takes two breadth-first walks: the first finds a farthest node, and the second finds the farthest node from that one. With about `n × m` joins and each measurement costing `n + m`, this is O(n × m × (n + m)) time. It is correct, but far too slow for a hundred thousand nodes.

## Farthest distance from every node

A join creates a path through the new edge. Its length is the farthest distance from one join point, inside its own tree, plus one for the new edge, plus the farthest distance from the other join point. Longer paths that stay inside one tree are already counted by that tree's diameter. So the answer is the largest of the two diameters and the best such sum. Finding each node's farthest distance takes one walk per node: O(n² + m²) time.

## Diameters and the centre of each tree

The best join point in a tree is its centre, the node whose farthest distance is smallest. In a tree with diameter `d`, that farthest distance is `(d + 1) // 2`, which is half of `d` rounded up. So the answer is

`max(d1, d2, (d1 + 1) // 2 + (d2 + 1) // 2 + 1)`

Each diameter comes from two walks, so the whole thing is O(n + m) time.

On the second example, the first tree has diameter 3, so its rounded half is 2. The star has diameter 2, so its rounded half is 1. The sum plus one gives 4, which is larger than both diameters, so the answer is 4.
