You are given the root of a binary search tree. Every node holds a different number. All the numbers in a node's left subtree are smaller than the node's number, and all the numbers in its right subtree are larger.

Change each node's number to its own number plus every larger number in the tree. Always add the original numbers, as they were before any change.

The tree keeps its shape. Return its root.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes is in the range `[1, 100]`.
- `0 <= value <= 100` for every node.
- Every value in the tree is different from the others.
