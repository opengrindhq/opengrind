A list `level_order` holds the values of a binary search tree, read row by row from the top: the root first, then each row from left to right. A missing child leaves no entry behind, so the list has exactly one entry per node.

Rebuild the tree that the list describes. The tests check only the list you return, not the tree you build. Every value in a node's left branch is smaller than that node, and every value in its right branch is larger. Return all the values in sorted order, obtained by visiting a node's left branch, then the node, then its right branch.

## Constraints

- `1 <= level_order.length <= 10^5`
- `0 <= level_order[i] <= 10^5`
- All values are distinct.
- The list is always the level-order traversal of a valid binary search tree.
