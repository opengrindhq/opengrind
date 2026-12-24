A binary tree is given by its root node. Each node holds an integer and may have a left child and a right child. Values may repeat.

The root is on the top row, and every child sits one row below its parent. Rows read from left to right. A left child comes before its right sibling, and the children of one node come before the children of any node later in its row.

Find the deepest row of the tree. Return the value of the node furthest left on it. That node may be on the right side of the root, and it may be a right child.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

The tree is written as a list, one row at a time from the top, each row left to right. The first entry is the root. Then come the two child slots of each node in turn, with `null` for a missing child. A missing node has no slots of its own, and trailing `null` entries are left out.

## Constraints

- The tree has between 1 and 10^4 nodes.
- Each node's value is between -2^31 and 2^31 - 1, inclusive.
