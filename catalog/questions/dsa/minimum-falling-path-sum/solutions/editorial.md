## Try every path

A falling path picks one cell in each row, and each step down moves one column left, straight, or right. From a cell there are up to three next cells. Try them all: from each top cell, recurse into the three cells below, and keep the cheapest total. This is correct, because it visits every falling path. But the number of paths grows by up to three with each row. For 100 rows that is far too many. O(3ⁿ) time, O(n) space for the recursion.

## Best sum to each cell, row by row

The cheapest path that ends at a cell is that cell's value plus the cheapest path that ends at one of the three cells above it. So you do not need to keep every path. Keep one row of cheapest sums, and build the next row from it.

On the first example, `[[3, 6, 1], [8, 2, 5], [4, 7, 9]]`, the cheapest sums go like this:

| Row | Cheapest sum to each cell |
|---|---|
| Top | 3, 6, 1 |
| Middle | 8 + 3 = 11, 2 + 1 = 3, 5 + 1 = 6 |
| Bottom | 4 + 3 = 7, 7 + 3 = 10, 9 + 3 = 12 |

The smallest in the bottom row is 7, so that is the answer. Each cell in the middle row reads the cells above it: the middle right, 5, reaches the top 1 straight above it, and the middle centre, 2, reaches the same 1 by a diagonal step.

The steps are:

1. Copy the top row as the current sums.
2. For each lower row, give each cell its value plus the smallest current sum among the cells it can be reached from, which stay inside the grid.
3. Return the smallest sum in the last row.

Each row costs O(n) with a constant amount of work per cell. There are n rows, so the time is O(n²), and the space is one row, O(n).
