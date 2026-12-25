You are given a rooted tree in which each node can have any number of children. Its nodes are labelled with the numbers 1 to N, each used once.

The tree comes as one flat list, `tokens`. It starts with the label of the root. Then comes one group for each node, in level order: the root first, then level by level, from left to right. A node's group lists its children in order and ends with -1. A node with no children has a group that is just -1.

<figure data-figure="question"></figure>

Build a binary tree with the same labels by this rule, and return its root:

- The root is the root of the given tree.
- The left child of a node is its first child in the given tree. A node with no children has no left child.
- The right child of a node is its next sibling, the child listed right after it under the same parent. The root and the last child of each parent have no right child.

## Constraints

- `1 <= N <= 10^5`, where N is the number of nodes.
- `tokens` has exactly `2 * N` numbers.
- Labels are the numbers `1` to `N`, each used once. The root can have any label.
- The list always describes a valid tree.
