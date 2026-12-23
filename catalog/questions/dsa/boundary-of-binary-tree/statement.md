A binary tree is given by its root node. Each node holds an integer and may have a left child and a right child. Values may repeat. A leaf is a node with no children.

The tree is written as a list, one level at a time from the top, each level left to right. The first entry is the root. Then come the two child slots of each node in turn, with `null` for a missing child. A missing node has no slots of its own, and trailing `null` entries are left out.

The boundary of the tree has four parts, read in this order:

1. **The root.** It is never counted as a leaf, even when it has no children.
2. **The left side, top down.** Start at the root's left child. From each node, go to its left child, or to its right child if it has no left one. Stop at the first leaf, which is not part of the side.
3. **The leaves, left to right.** These are all the leaves of the tree, at any depth.
4. **The right side, bottom up.** Start at the root's right child. From each node, go to its right child, or to its left child if it has no right one. Stop at the first leaf, which is not part of the side. List these nodes from the lowest up.

If the root has no left child, there is no left side. If it has no right child, there is no right side.

Return the values of the boundary, in that order.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10,000 nodes.
- Each value is between -1000 and 1000, inclusive.
