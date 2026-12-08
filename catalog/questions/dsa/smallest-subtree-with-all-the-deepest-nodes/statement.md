A binary tree is given as a list in level order: the root first, then each level from left to right, with `null` for each missing child. Trailing `null`s are dropped.

The depth of a node is the number of edges on the path from the root down to it, so the root has depth 0. A deepest node is one with the greatest depth in the whole tree. There may be more than one.

The subtree of a node is that node together with all of its descendants. A subtree is smaller than another if it has fewer nodes.

Return the root of the smallest subtree that contains every deepest node of the tree, in the same list format. If there is only one deepest node, the answer is the subtree rooted at that node.

## Constraints

- The number of nodes is between 1 and 500.
- Every node value is between 0 and 500.
- No two nodes have the same value.
