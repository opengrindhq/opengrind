You are given the root of a binary tree. Every node holds a positive whole number, and values may repeat.

The root is at depth 1, its children are at depth 2, and so on. A leaf is a node with no children. A left leaf is a leaf that is the left child of its parent.

Return the value of the deepest left leaf. If several left leaves share the greatest depth, return the largest of their values.

<figure data-figure="question"></figure>

In the examples the tree is written as a list, one level at a time from the top, each level left to right. `null` marks a missing child. A missing node has no entries of its own, and `null` entries at the end may be left out.

## Constraints

- The tree has between 2 and 100,000 nodes.
- Every value is between 1 and 10,000.
- The tree always has at least one left leaf.
