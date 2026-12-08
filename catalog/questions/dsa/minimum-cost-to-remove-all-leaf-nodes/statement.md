A binary tree has a cost on every node except the root. The cost of a node is the value stored in it, and it is the price of cutting the edge from that node to its parent. The root's value is not used.

The tree is given in level order, with null for a missing child. Each node has at most two children.

Cutting an edge removes the node below it, along with everything under that node. You can cut as many edges as you like. A leaf is a node other than the root that has no children. Cut edges so that no leaf is still connected to the root.

Return the least total cost of the cuts. If the tree is only the root, it has no leaves, so the answer is 0.

## Constraints

- The tree has at least 1 node and at most `10^5` nodes.
- Every node value is from 0 to `10^4`, the root's included.
- The root's value is ignored.
