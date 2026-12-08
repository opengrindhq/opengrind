Every node of a binary search tree holds a distinct number. The numbers in a node's left subtree are all smaller than the node's number, and the numbers in its right subtree are all larger.

Change each node's number to its own number plus the total of every original number in the tree that is larger than it. Return the root of the changed tree.

## Constraints

- The number of nodes is in the range `[1, 100]`.
- `0 <= value <= 100` for every node.
- Every value in the tree is different from the others.
