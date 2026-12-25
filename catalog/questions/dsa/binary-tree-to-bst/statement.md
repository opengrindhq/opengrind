You are given the root of a binary tree with `N` nodes. Every node holds a different integer.

Change the values so the tree becomes a binary search tree. In a binary search tree, every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger.

The shape must stay the same: every node keeps its left and right children, and only the values change.

Return the root of the converted tree. The values are distinct, so there is exactly one correct answer.

The tree below is the second example. It breaks the rule: 20 is on the left of 10.

<figure data-figure="question"></figure>

Trees are written level by level from the top, with `null` for a missing child and trailing `null`s left off.

## Constraints

- `1 <= N <= 10^5`
- `-10^9 <= value of each node <= 10^9`
- All node values are distinct.
