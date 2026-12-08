You are given a generic tree of integers. Every node can have any number of children, and each value is an integer.

The tree comes as one list of integers, `encoding`, in level order: the order you get by visiting the root, then its children, then their children, and so on, with each level read left to right. The list starts with the root's value. Then, for each node in that same order, it gives the node's number of children, followed by that node's children's values.

A node is special when every value on the path from the root down to it, including the root and the node itself, is different from every other value on that path.

Return how many nodes in the tree are special.

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^9 <= value <= 10^9`
- `encoding` always describes one valid tree, so its length is twice the number of nodes
