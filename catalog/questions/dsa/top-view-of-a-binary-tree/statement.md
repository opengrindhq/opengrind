Given the root of a binary tree, return its top view: the values of the nodes you see when the tree is viewed from above.

Give every node a column. The root is in column 0. A left child is one column left of its parent, and a right child is one column right of its parent. Each column shows only the node in it that is closest to the root. If two nodes in a column are the same distance from the root, show the one that comes first when that level is read from left to right.

Return the shown values from the leftmost column to the rightmost column.

## Constraints
- `1 <= number of nodes <= 10^4`
- `-10^3 <= Node.val <= 10^3`
