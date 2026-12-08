A binary tree is handed to you through its root node. Every node holds a different whole number.

The root is at depth 0, and each step down adds 1 to the depth. Nodes at the same depth form a level. Read a level from left to right.

Pick any two nodes on the same level and exchange their values. The nodes themselves stay where they are.

Return the fewest exchanges needed so that every level, read from left to right, has its values in strictly increasing order.

## Constraints

- `1 <= number of nodes <= 10^5`
- `1 <= Node.val <= 10^5`
- All values in the tree are different.
