You are given the `root` of a binary tree. Each node holds an integer.

Fold the tree along a vertical line through the root, so the left side lands on the right side. The tree is **symmetric** when both of these hold:

- Every node lands on a node with the same value.
- Every missing child lands on a missing child.

Return `true` if the tree is symmetric, and `false` if not.

<figure data-figure="question"></figure>

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. A missing node has no entries for children of its own, and trailing `null` entries are left out. The tree always has a root, and a tree of one node is symmetric. Values may repeat.

## Constraints

- The tree has between `1` and `1000` nodes.
- `-100 <= Node.val <= 100`
