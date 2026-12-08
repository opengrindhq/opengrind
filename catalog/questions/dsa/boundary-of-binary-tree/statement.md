Picture the outline of a binary tree as four strips, read in sequence: first the top node, then a chain running down the left side, then every bottom node from left to right, and finally a chain running up the right side.

The top node never counts as a bottom node, even when it has no children. The left chain begins at the top node's left child, and it keeps going through nodes that have children. At each such node the chain moves to the left child, or to the right child when the left one is missing. Bottom nodes never join a chain. The right chain is built alike, starting at the top node's right child, but at each node it moves to the right child first, or to the left child when the right one is missing. It is read from its far end back toward the top.

Return the values of the outline, in order, for the tree whose top node is `root`.

## Constraints

- `1 <= number of nodes <= 10000`
- `-1000 <= Node.val <= 1000`
