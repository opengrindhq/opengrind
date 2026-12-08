Given the root of a binary search tree that may hold repeated values, return every mode. A mode is a value that appears at least as often as any other value in the tree. If several values tie for the most appearances, return all of them in any order.

A binary search tree here means that every node's left subtree holds only values less than or equal to the node, and every node's right subtree holds only values greater than or equal to the node. Both subtrees are binary search trees too.

Try to use no extra space beyond what the walk through the tree needs for its own bookkeeping.

## Constraints

- The number of nodes is in the range `[1, 10^4]`.
- `-10^5 <= Node.val <= 10^5`
