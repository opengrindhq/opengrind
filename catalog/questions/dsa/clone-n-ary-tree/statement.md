A tree is made of nodes. Each node holds an integer `val` and a list `children` of its child nodes, in order. A node can have any number of children. The tree has one root, the node at the top. A tree with no nodes has no root.

Make a deep copy of the tree: a second tree with the same values, the same shape, and the children in the same order. Every node of the copy must be a new node, so no node of the copy may also be a node of the original.

Return the root of the copy.

## Constraints

- The number of nodes is between `0` and `10^4`.
- The depth of the tree is at most `1000`: no path from the root down has more than `1000` nodes.
- `-10^4 <= val <= 10^4` for every node.
