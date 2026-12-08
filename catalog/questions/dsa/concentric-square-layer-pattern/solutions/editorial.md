## Fill each cell from two distances

The grid has `2n-1` rows and `2n-1` columns, so its middle sits at position `n-1` in both directions. Take any cell. Measure how far its row is from the middle row, and how far its column is from the middle column. The value is one more than the smaller of those two distances.

Why the smaller one? Cells with the same smaller distance get the same value. The middle row and middle column are all 1, and values grow as you move away from them toward the corners. Using the larger distance would give a different grid: for n = 2 every cell except the centre would be 2.

Each cell needs two subtractions, two absolute values and a minimum, so the work per cell is constant. There are `(2n-1)` squared cells, so the time is O(n^2). The output itself takes O(n^2) space, and nothing else is stored.

## Walkthrough for n = 2

The grid is 3 by 3 and the middle is at position 1. Take the top-left corner, at row 0 and column 0. Its row distance is 1 and its column distance is 1. The smaller is 1, so the value is 2.

Now the top middle cell, at row 0 and column 1. Its row distance is 1 and its column distance is 0. The smaller is 0, so the value is 1. The centre has both distances 0, so it is 1 as well.

The finished grid is 2 1 2, then 1 1 1, then 2 1 2. Each cell took one constant-time step, and the 9 cells took 9 steps in total.
