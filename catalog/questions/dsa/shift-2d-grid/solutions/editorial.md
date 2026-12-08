## Shift one step at a time

Repeat `k` times. Each time, make a new grid where every value has moved one cell along in reading order, and the value in the last cell has wrapped to the first. Reading order means the cells of each row left to right, then the next row.

This is correct and simple. With at most 50 by 50 cells and `k` up to 100, it does about 250,000 cell moves in the worst case, which is fast enough. The time is O(k × m × n), and the space is O(m × n) for each new grid.

## Move each value to its new index

Read every cell in reading order into one list of `m × n` values. A single shift moves the value at position `p` to position `p + 1`, with the last position wrapping to the first. So `k` shifts move it to `(p + k)` modulo the cell count. Write each value to that new position, then cut the list back into rows of `n`.

On the grid `[[1, 2], [3, 4]]` with `k = 1`, the list is `1, 2, 3, 4`. The value at position 0 moves to 1, and so on, and the 4 at position 3 wraps to position 0. The new list is `4, 1, 2, 3`, which folds into `[[4, 1], [2, 3]]`.

The time is O(m × n), since each cell is read and written once. The space is O(m × n) for the new grid. The cell count is the modulus, which is why `k` can be reduced before the loop even when it is larger than a row.
