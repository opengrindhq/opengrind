You are given the root of a binary tree. Each node holds a positive integer, and values may repeat.

A leaf is a node with no children. The depth of a node is the number of steps down from the root to reach it, so the root has depth 0. The deepest leaves are the leaves at the greatest depth in the tree. There may be one or several.

Return the sum of the values of the deepest leaves.

<figure data-figure="question"></figure>

In the examples the tree is written as a list, one level at a time from the top, each level left to right. `null` marks a missing child. A missing node has no entries of its own, and `null` entries at the end are left out.

## Constraints

- The number of nodes in the tree is in the range `[1, 10^4]`.
- `1 <= Node.val <= 100`
