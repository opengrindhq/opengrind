A binary tree is full when every node has either no children or exactly two children. A node with only one child breaks the rule, whichever side that child is on.

You are given a binary tree as `root`. Return `true` if the tree is full, and `false` otherwise.

The tree is given in level order: the root first, then each level from left to right. A `null` marks a missing child, so the list keeps those gaps. Trailing `null` values may be left out. The tree has at least one node.

## Constraints

- `1 <= number of nodes <= 10^5`
- `1 <= value of each node <= 10^9`
- Values can repeat
