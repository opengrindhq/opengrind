A binary tree has one root. Each node has at most one left child and at most one right child. The root sits on row 0, and every child sits one row below its parent.

Find the deepest row of the tree. Among the nodes on that row, take the one furthest to the left and return its value. Order the nodes of a row as they sit when the tree is drawn: a left child comes before its right sibling, and nodes under an earlier parent come before nodes under a later parent. If the deepest row has a single node, that node is the answer.

## Constraints

- The tree has between 1 and 10^4 nodes.
- Each node's value is between -2^31 and 2^31 - 1.
