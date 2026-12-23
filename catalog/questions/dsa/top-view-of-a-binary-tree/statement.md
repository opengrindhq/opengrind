A binary tree is given by its root node. Each node holds an integer and may have a left child and a right child. Values may repeat.

The tree is written as a list, one level at a time from the top, each level left to right. The first entry is the root. Then come the two child slots of each node in turn, with `null` for a missing child. A missing node has no slots of its own, and trailing `null` entries may be left out.

Give every node a column. The root is in column 0. A left child is one column left of its parent, so its column is one less. A right child is one column right, so its column is one more.

Now look at the tree from above. In each column you see only one node, the one closest to the root. If several nodes in a column are equally close to the root, you see the one that comes first when their level is read from left to right.

Return the values you see, from the leftmost column to the rightmost.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10,000 nodes.
- Each value is between -1,000 and 1,000, inclusive.
