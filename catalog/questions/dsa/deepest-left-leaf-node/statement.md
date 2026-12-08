You are given the root of a binary tree. Every node holds a positive whole number.

The root is at depth 1, its children at depth 2, and so on. A leaf is a node with no children. A left leaf is a leaf that is the left child of its parent.

Return the value of the deepest left leaf. If several left leaves share the greatest depth, return the largest of their values.

The input is a list giving the tree in level order: the root first, then each level from left to right. A `null` marks a missing child, and the children of a missing node are not listed. Trailing `null`s may be left off.

## Constraints

- The tree has between 2 and 100,000 nodes.
- Every value is between 1 and 10,000.
- The tree always has at least one left leaf.
