## Level by level, filing each value under its column

Give every node a column. The root is column 0, a left child is one column less than its parent, and a right child is one more.

Walk the tree breadth first. Keep a queue of (node, column) pairs. Take the front pair, append its value to that column's list, then queue its left child (column minus one) and its right child (column plus one). Finally, return the lists in order of column number, from smallest to largest.

Breadth-first order does the sorting that the statement asks for. Rows are visited top to bottom. Within one row, the queue keeps left children ahead of right children, because the left child of an earlier node is queued before the right child of a later node. So each column already lists its values top to bottom, and left before right when they share a row.

On the first example, `root = [4, 2, 7, 1, 3, 6, 9]`, the queue visits 4, then 2 and 7, then 1, 3, 6 and 9. Column 0 gets 4, then 3, then 6, because 3 is under the left side of the root and 6 is the left child of 7.

Time is O(n) for the walk and O(n log n) to sort the column numbers. Space is O(n).
