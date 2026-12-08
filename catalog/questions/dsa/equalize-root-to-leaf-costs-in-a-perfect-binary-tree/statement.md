A perfect binary tree has `n` nodes, numbered from 1 to `n`. Node 1 is the root. Node `i` has a left child `2 * i` and a right child `2 * i + 1`, whenever those numbers are at most `n`. Nodes with no children are the leaves.

Node `i` has a cost, given as `cost[i - 1]`. You may raise the cost of any node by 1, as many times as you like. Measure a path by adding up the costs of its nodes, from the root down to a leaf.

Return the fewest raises needed so that every root-to-leaf path has the same cost.

## Constraints

- `3 <= n <= 10^5`
- `n + 1` is a power of 2
- `cost.length` equals `n`
- `1 <= cost[i] <= 10^4`
