You are given a rooted tree in which each node can have any number of children. Its nodes are labelled with the numbers 1 to N, each used once.

The tree comes as one flat list. It starts with the label of the root. Then, for each node in level order (the root first, then level by level from left to right), it lists that node's children in their given order, followed by -1 to close that node's group. Every node has exactly one group, so the list has 2N numbers.

Return the root of a binary tree with the same labels, built by this fixed rule. The left child of each node is its first child in the original tree. The right child of each node is the next child of the same parent. A node with no children has no left child, and the last child of a parent has no right child. The root of the binary tree is the root of the original tree.

## Constraints

- `1 <= N <= 10^5`, where N is the number of nodes.
- The list has exactly `2 * N` numbers.
- Labels are the numbers `1` to `N`, each used once. The root can have any label.
- The list always describes a valid tree.
