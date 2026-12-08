## Scan each column

Find the leftmost and rightmost columns. For each column in turn, walk the whole tree, collect the nodes that sit in that column with their rows and values, sort them by row and then by value, and keep the values in that order.

Each column needs a pass over the whole tree, so this is O(n × w) time, where `w` is the number of columns. With at most 1,000 nodes that is at most about a million steps, so this approach is fast enough at the limit. Every column between the leftmost and rightmost has at least one node, so no column is skipped.

## Sort one record per node

Walk the tree once. For each node, record a triple of column, row and value. A left child is one column to the left and one row down. A right child is one column to the right and one row down. Sort the triples by column, then row, then value. That puts every node in its final place, so one pass over the sorted list can start a new list each time the column changes.

Walk through `[5, 2, 9, null, 6, null, 1]`. The nodes are:

- 5 at column 0, row 0
- 2 at column -1, row 1
- 9 at column 1, row 1
- 6 at column 0, row 2
- 1 at column 2, row 2

Sorted by column, row and value, the records run through columns -1, 0, 1 and 2. Column 0 holds 5, then 6. The answer is `[[2], [5, 6], [9], [1]]`.

This takes O(n log n) time for the sort and O(n) extra space.
