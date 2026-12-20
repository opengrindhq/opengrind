Decide whether a binary tree is a valid binary search tree. The tree is given by its `root`, and it has at least one node.

A node's left side is its left child and everything under it; its right side is the same on the right. The tree is valid when, at every node, every value in the left side is strictly smaller than the node's value and every value in the right side is strictly larger. So a value equal to one of its ancestors breaks the rule.

<figure data-figure="question"></figure>

Return `true` if the tree is valid, and `false` otherwise.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. So `[2, null, 4]` is a node 2 with no left child and a right child 4.

## Constraints

- `1 <= number of nodes <= 10^4`
- `-2^31 <= node value <= 2^31 - 1`
