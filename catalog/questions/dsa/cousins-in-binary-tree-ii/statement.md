A binary tree's root is handed to you. Overwrite each node's number with the total of its cousins' numbers, using the numbers the nodes held before any overwriting began.

Cousins are nodes on the same level whose parents differ. Siblings never count as cousins. A node with no cousins ends up holding 0.

Hand back the same tree with the new numbers in place. The layout of the tree does not change.

## Constraints

- The number of nodes is in the range `[1, 10^5]`.
- `1 <= Node.val <= 10^4`
