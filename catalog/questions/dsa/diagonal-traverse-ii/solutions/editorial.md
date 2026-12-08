## Sort the cells by diagonal

Write down each cell with its row `i` and column `j`. Cells on the same diagonal share `i + j`. Sort all cells by `i + j`, and for equal sums put the lower row first, so sort by `-i` as the second key. Read the values in that order.

This is correct. With at most 100,000 cells, sorting is fast enough. It is O(n log n) time and O(n) space, where n is the total number of cells.

## One list per diagonal

Sorting does more than the problem needs. Scan the rows from top to bottom and add each value to the list for its diagonal, `i + j`. Inside a list, cells sit from the top row down. Then read the lists in order, each one reversed, so the lowest row comes first.

Take `nums = [[5, 1], [2], [9, 8, 4]]`:

| Cell (row, col) | Value | Diagonal |
|---|---|---|
| (0, 0) | 5 | 0 |
| (0, 1) | 1 | 1 |
| (1, 0) | 2 | 1 |
| (2, 0) | 9 | 2 |
| (2, 1) | 8 | 3 |
| (2, 2) | 4 | 4 |

Diagonal 1 holds `[1, 2]` from the top down. Reversed, it gives 2, 1. Joining the diagonals gives 5, 2, 1, 9, 8, 4.

Each cell is added once and read once. The method is O(n) time and O(n) space.
