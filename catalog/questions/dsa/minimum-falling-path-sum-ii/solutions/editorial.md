## Try every column above

Take a cell in column `j`. The row above can end in any column except `j`. Look at all of those cells, take the cheapest sum, and add the current cell. Doing this for every cell is correct, because every valid path is covered. But each cell scans a whole row, and there are `n` rows of `n` cells. That is O(n³) time and O(n) space. At the largest size, 200 by 200, that is about 8 million steps. That runs fast enough within the limits, so it is a sound first answer.

## Keep two cheapest sums per row

The row above matters through two numbers only: its cheapest sum, and the cheapest sum in a different column. For a cell in column `j`, use the cheapest sum if it sits in another column. If it sits in column `j`, use the runner-up instead. Keep both numbers for each row, and each row takes one pass. That is O(n²) time and O(n) space.

Walk through example 3, `[[2, 7, 4], [6, 1, 8], [3, 5, 9]]`:

| Row | Sums per column | Cheapest (column) | Cheapest elsewhere |
|---|---|---|---|
| 0 | 2, 7, 4 | 2 (column 0) | 4 |
| 1 | 10, 3, 10 | 3 (column 1) | 10 |
| 2 | 6, 15, 12 | 6 (column 0) | 12 |

In row 1, the cell in column 0 sits in the same column as the cheapest sum above, so it uses the runner-up, 4. The answer is 6: pick 2, then 1, then 3.
