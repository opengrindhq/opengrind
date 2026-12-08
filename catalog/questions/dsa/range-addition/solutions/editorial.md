## Add to each cell

Go through the updates in order. For each one, add its value to every cell from `start` to `end`. The row you have at the end is the answer.

This is correct, since each update is applied as stated. But a wide range is visited again for every update that touches it. With 10,000 updates over 100,000 cells, that can be a billion steps: O(k * n) time, O(n) space.

## Difference array

Keep a second row of changes, one cell longer than the answer. For each update, add its value at the cell `start`, and subtract it at the cell just after `end`. Now the changes row holds only the edges of each range.

Then walk the row from the left, keeping a running total. The total at each cell is the sum of everything added at or before it, and that is exactly the sum of the updates covering that cell. The extra cell at the end lets a range that reaches the last cell be closed too.

On the first example, `length = 4` and `updates = [[0, 1, 5], [1, 3, -2]]`, the changes row starts as `[0, 0, 0, 0, 0]`. The first update gives `[5, 0, -5, 0, 0]`. The second gives `[5, -2, -5, 0, 2]`. The running totals are `5`, `3`, `-2`, `-2`, which is the answer.

This takes O(n + k) time and O(n) space.
