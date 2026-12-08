## Scan out from each empty cell

For each empty cell, walk out in the four directions. Count the enemies you pass, and stop at a wall or the edge of the grid. Keep the best total. This is correct, since each bomb is simulated exactly.

But a large open grid makes each scan long, and the same stretches are walked over and over from neighbouring cells. On a 500 by 500 grid this is too slow. Time is O(m n (m + n)), and space is O(1).

## Count each stretch once

A walk to the left or right from an empty cell stops at the same walls for every empty cell in that stretch. So the enemies it reaches are the same for all of them. Split each row into stretches at its walls, count the enemies in each stretch once, and give every cell of the stretch that count. Do the same for each column.

For an empty cell, the answer is its row count plus its column count. Take the best over all empty cells.

Take the first example, `0 E 0 0 / E 0 W E / 0 E 0 0`, and the bomb at row 1, column 1:

- Its row stretch is the cells left of the wall at column 2, which hold one enemy (column 0). The row count is 1.
- Its column stretch is the whole column, which holds two enemies (rows 0 and 2). The column count is 2.

The total is 3, which is the answer.

Time is O(m n): each cell is visited a constant number of times, once per direction pass. Space is O(m n) for the two count grids. The counts can be kept with only one row or column of memory at a time, which is a good follow-up.
