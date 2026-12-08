## Check each cell against its row and column

For each cell, scan its row for the smallest value and its column for the largest. If the cell's value matches both, it is lucky.

Each cell costs a row scan and a column scan, so the work is O(m · n · (m + n)) time and O(1) extra space. At 50 by 50 that is at most a few hundred thousand steps, which is fast enough to pass every test. The limits are small on purpose, so this simple approach is a sound answer.

## Record row minimums and column maximums

The same row scan is repeated for every cell in that row, and the same column scan for every cell in that column. So do each scan once. Find the smallest value of every row, and the largest value of every column. Then a cell is lucky when its value equals its row's minimum and its column's maximum.

Take the matrix `[[1, 2, 3], [12, 14, 10], [5, 6, 7]]`. The row minimums are 1, 10 and 5. The column maximums are 12, 14 and 10. Check the cells that equal their row minimum: 1 at the top left has column maximum 12, so it fails. 10 in the middle row has column maximum 10, so it passes. 5 at the bottom left has column maximum 12, so it fails. The answer is `[10]`.

This takes O(m · n) time for the scans and the final check, and O(m + n) space for the two summaries.
