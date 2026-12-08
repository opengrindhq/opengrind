## Add up the rectangle on every query

Keep the grid as it is. An update writes one cell, which is O(1). A query adds up each row of its rectangle, so it reads every cell inside the rectangle: up to 40,000 of them. This is correct and simple. At these limits it can pass, because each row is one slice in Python, but the cost of a query grows with the grid, so the limits point to a faster method.

## Rebuild the prefix totals after each update

Keep `prefix[i][j]`, the sum of every cell above row `i` and left of column `j`. Then any rectangle is four lookups: the total at its bottom right corner, minus the totals above and to the left, plus the corner that was taken away twice.

A query is now quick. But one changed cell alters every total below and to the right of it, so each update rebuilds the table. That costs O(mn) per update, and with many updates it is too slow.

## Two-dimensional binary indexed tree

Store the totals in a Fenwick tree over rows and columns. Each tree cell holds the sum of a block of the grid, and the block's size comes from the lowest set bit of the cell's row and column numbers.

An update adds its change to every block that contains the cell. A query takes the four corner totals and combines them. Each step jumps by a lowest set bit, so each operation touches about log m times log n cells.

On the first example, `[[1, 2], [3, 4]]`, the sum of the grid is 10. In the tree, cell (0, 0) lies in all four blocks of this small grid. So `update(0, 0, 5)` adds +4 to each of them, and the same query now gives 14.

Each operation is O(log m · log n) time, and the tree holds O(mn) numbers.
