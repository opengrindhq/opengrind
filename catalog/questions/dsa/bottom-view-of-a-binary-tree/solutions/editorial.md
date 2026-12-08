## One level-order pass, the last node per column wins

Give every node its column: a left child is one less, a right child is one more. Walk the tree level by level, depth by depth and left to right within a depth. Each node overwrites its column's entry. At the end, read the columns in order.

Level order visits every node of a depth before any node one deeper, so the last node in a column is the furthest from the root. Within one depth, the node further to the right comes later, which is the tie rule. Each node is visited once, so this takes O(n) time to walk the tree, plus the sort of the columns, and O(n) space.

On the example `[1, 2, 3, 4, 5, 6, 7]`, the walk visits 1 (column 0), 2 (column -1), 3 (column 1), 4 (column -2), 5 (column 0), 6 (column 0), and 7 (column 2). Column 0 is overwritten by 5 and then by 6, so it ends as 6. The answer is `[4, 2, 6, 3, 7]`.
