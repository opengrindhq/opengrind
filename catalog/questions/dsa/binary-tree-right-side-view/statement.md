A binary tree is given by its root node. Each node holds an integer and may have a left child and a right child. Values may repeat.

The tree is written as a list, one level at a time from the top, each level left to right. The first entry is the root. Then come the two child slots of each node in turn, with `null` for a missing child. A missing node has no slots of its own, and trailing `null` entries are left out.

Imagine standing to the right of the tree. On each level you see only one node, the one furthest to the right. It hides the rest of its level, even when it is on the left side of the root.

Return the values you see, from the top level down. Return an empty list for an empty tree.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 0 and 100 nodes.
- Each value is between -100 and 100, inclusive.
