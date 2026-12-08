## Try every path

From a starting row, each step has up to three choices, so the number of paths grows like 3 to the power of M. Trying them all is correct, but exponential: about O(3^M) time per starting row, and O(M) space for the recursion.

## Best total column by column

Let `best[r]` be the most gold collectable on any path that starts in the first column and ends at row `r` of the current column. The first column is just the gold itself. To fill the next column, each row `r` takes its own gold plus the largest `best` value among rows `r - 1`, `r` and `r + 1` of the column before, using only the rows that exist. The answer is the largest value in the last column.

Each column takes one pass over N rows, so the time is O(N * M), and the space is O(N), since only one column is kept.

Walk through example-1, a mine with 3 rows and 4 columns. The best totals for each column, top to bottom, are:

Column 0: 2, 4, 3
Column 1: 9, 4, 11
Column 2: 10, 17, 12
Column 3: 20, 19, 18

The largest value in the last column is 20. That is the path that starts in the middle row with gold 4, then goes right-down to 7, right-up to 6, and right-up to 3.
