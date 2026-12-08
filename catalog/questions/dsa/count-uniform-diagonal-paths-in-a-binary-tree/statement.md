You are given the root of a binary tree. Each node holds an integer.

A diagonal is a run of nodes going down the right side of the tree. It starts at the root or at a node that is a left child. From there it steps from each node to its right child, and it ends at the first node with no right child. The whole run is one diagonal, so a part of a run is not a diagonal of its own.

A diagonal counts when it has at least two nodes and all of its values are equal.

Return how many diagonals count.

The tree is given in level order, with null for each missing child. An empty tree is an empty list.

## Constraints

- The tree has at most 100,000 nodes, and it may be empty.
- Each value is an integer from 0 to 10,000.
