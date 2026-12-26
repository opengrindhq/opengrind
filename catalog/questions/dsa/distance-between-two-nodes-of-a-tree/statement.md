You are given a binary tree and two values, `a` and `b`. The tree is given as a list of its values in level order, with `null` where a position has no node. Every value in the tree is different, and both `a` and `b` appear in the tree.

Return the minimum number of edges on a path between the node holding `a` and the node holding `b`. A path follows the tree's edges, up and down. The distance from a node to itself is 0.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10^5 nodes.
- Node values are integers from -10^9 to 10^9.
- `a` and `b` may be equal.
