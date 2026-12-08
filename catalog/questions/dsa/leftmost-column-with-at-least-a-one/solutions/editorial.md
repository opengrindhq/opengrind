## Walk the matrix from the top right

Every row is sorted, so in each row the zeros come first and then the ones. The leftmost column with a one is the leftmost column where some row turns from zero to one. The matrix can only be read one cell at a time, and the calls are limited, so the walk must look at few cells.

The first approach searches each row separately. A binary search finds a row's first one in about log n calls. Keeping the best column found so far means each later row only searches to the left of it. This is correct and uses at most about 800 calls on a 100 by 100 matrix, but it does more work than needed.

The optimal approach walks a staircase from the top right corner. Look at the cell at the current row and column. If it is a one, the answer is this column or further left, so record it and step left. If it is a zero, this row has no one at or left of the current column, so no row above or below can be helped by it, and the walk steps down.

The walk ends when it runs off the bottom or the left side. Every cell it looks at is a step in one direction, so it makes at most rows plus columns calls, and time is O(m + n). Space is constant.

Walk through example-1, where the matrix is `0 1 1 1`, `0 0 0 1` and `0 0 1 1`. The walk starts at row 0, column 3, which is a one. It records 3 and steps left. Column 2 is a one, so it records 2 and steps left. Column 1 is a one, so it records 1 and steps left. Column 0 of row 0 is a zero, so the walk steps down. Row 1 and row 2 at column 0 are both zeros, and the walk leaves the matrix. The answer is 1.
