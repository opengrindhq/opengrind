A binary tree stores a distinct value in every node. A leaf is a node with no children. Each edge joins a node to one of its children, and you may walk an edge in either direction.

Given the root of the tree and a value `k` held by some node, return the value of the leaf that is nearest to that node. Distance is the number of edges walked along the tree.

If the node holding `k` is itself a leaf, the answer is `k`. If several leaves are equally near, return the smallest of their values.

## Constraints

- The number of nodes is at least 1 and at most 1000.
- `1 <= value <= 1000` for every node.
- All values are distinct.
- `k` is the value of some node in the tree.
