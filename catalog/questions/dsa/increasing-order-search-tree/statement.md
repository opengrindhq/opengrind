You are given the root of a binary search tree. For every node, all values in its left subtree are smaller, and all values in its right subtree are larger.

Rearrange the tree into one chain that runs from the smallest value to the largest:

- No node has a left child.
- Every node except the last has a right child: the node with the next larger value.

Reuse the existing nodes, and return the root of the new tree.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes is in the range `[1, 100]`.
- `0 <= Node.val <= 1000`
- All values are different.
