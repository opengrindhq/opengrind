You are handed the top node of a binary tree. Report the node values grouped by column.

Give the root column 0. A left child is one column to the left of its parent, and a right child is one column to the right. Return one list per column, from the leftmost column to the rightmost. Inside each list, the values go from top to bottom. When two nodes share a column and a row, the one on the left comes first.

Return an empty list for an empty tree.

## Constraints
- The number of nodes is in the range `[0, 100]`.
- `-100 <= Node.val <= 100`
