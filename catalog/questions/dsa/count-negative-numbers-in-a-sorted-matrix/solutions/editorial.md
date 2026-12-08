## Check every cell

Look at each of the `m × n` cells and count the negative ones. This is correct and simple. The grid is small, with at most 10,000 cells, so this works fine here. Time O(mn), space O(1).

## Binary search each row

Each row runs from largest to smallest, so its negatives form a tail at the right. Binary search finds where that tail starts. Count the cells from there to the end of the row, then add up the rows. Time O(m log n), space O(1).

## Walk the staircase

Start with a pointer on the last column of the top row. For each row, while the pointer's cell is negative, move the pointer left. Every cell to the right of the pointer is negative in this row, so add `n - 1 - pointer`. Then go down to the next row and keep the pointer where it is.

This works because a column only gets smaller going down. If a cell is negative, every cell below it is negative too, so the boundary never moves right. The pointer moves left at most `n` times, and each row adds one count. Time O(m + n), space O(1).

Walkthrough on `[[2, 0, -3], [1, -1, -4], [-2, -5, -6]]`:

- Row 0: the pointer starts at column 2. That cell is -3, so it moves to column 1, which is 0, and stops. Add 3 - 1 - 1 = 1.
- Row 1: column 1 is -1, so the pointer moves to column 0, which is 1, and stops. Add 3 - 1 - 0 = 2.
- Row 2: column 0 is -2, so the pointer moves to column -1 and stops. Add 3 - 1 - (-1) = 3.

The total is 6.
