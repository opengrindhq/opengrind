You are given the root node of a binary tree. Each node holds an integer and may have a left child and a right child. Values may repeat.

The tree is written as a list, one level at a time from the top, each level left to right. The first entry is the root. Then come the two child slots of each node in turn, with `null` for a missing child. A missing node has no slots of its own, and trailing `null` entries are left out.

Every node stands in a column. The root is in column 0. A left child is one column to the left of its parent, and a right child is one column to the right.

Now look at the tree from below. In each column you see only the node furthest down from the root. If two nodes of a column tie on depth, you see the one that comes later when that level is read left to right.

Return the values you see, from the leftmost column to the rightmost.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10,000 nodes.
- Each value is between -1,000 and 1,000, inclusive.
