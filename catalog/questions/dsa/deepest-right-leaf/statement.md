You are given a binary tree. The root is at depth 0, its children are at depth 1, and so on.

A right leaf is a node with no children that is the right child of its parent. The root has no parent, so it is never a right leaf.

Return the value of the deepest right leaf. If several right leaves share the greatest depth, return the value of the one furthest right when the tree is drawn with left children on the left. If the tree has no right leaf, return `-1`.

<figure data-figure="question"></figure>

The tree is written as a list, one level at a time from the top, each level left to right. `null` marks a missing child. A missing node has no entries of its own, and `null` entries at the end are left out.

## Constraints

- The tree has between 1 and 100,000 nodes.
- Each node value is an integer from 0 to 10,000, and values may repeat.
- The list has at most 200,000 entries, nulls included.
