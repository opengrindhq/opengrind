Every node of a binary tree holds a different value. A leaf is a node with no children. The distance between two nodes is the number of edges on the route between them, and a route may go up to a parent as well as down to a child.

You are given the root of the tree, `root`, and a value `k` held by one of its nodes. Return the value of the leaf nearest to that node.

<figure data-figure="question"></figure>

- If the node holding `k` is a leaf itself, return `k`.
- If several leaves are equally near, return the smallest of their values.

## Constraints

- The tree has between 1 and 1000 nodes.
- `1 <= value <= 1000` for every node.
- All values are distinct.
- `k` is the value of some node in the tree.
