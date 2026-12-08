## Scan the whole level order for each column

Give every node its column and list the nodes in level order, which is depth by depth and left to right within a depth. For each column from the leftmost to the rightmost, take the first entry in the list that sits in that column. That entry is the closest to the root, and it is the first of its depth, so the rule is met.

This is correct, but each column rescans the whole list. With `n` nodes and `w` columns that is O(n * w) time, which is quadratic for a long chain.

## One level-order pass, keep the first node per column

Walk the tree once, level by level, carrying each node's column: a left child is one less, a right child is one more. Keep a map from column to value. When a column is first met, store its node. Later nodes in that column are hidden and are ignored.

Level order meets every shallower node before any deeper one, so the first node in a column is the closest to the top. At the end, read the map in column order. This takes O(n) time to walk the tree, plus the sort of the columns, and O(n) space.

On the example `[1, 2, 3, 4, 5, 6, 7]`, the walk visits the root (column 0), then 2 (column -1), 3 (column 1), 4 (column -2), 5 (column 0, already seen), 6 (column 0, already seen), and 7 (column 2). The map holds -2: 4, -1: 2, 0: 1, 1: 3, 2: 7, so the answer is `[4, 2, 1, 3, 7]`.
