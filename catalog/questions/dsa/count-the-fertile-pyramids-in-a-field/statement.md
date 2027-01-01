A rectangular plot has `m` rows and `n` columns of cells. In `grid`, a fertile cell is 1 and a barren cell is 0.

A **pyramid** is a group of fertile cells that starts at one cell, its apex, and widens as it goes down. The row below the apex holds 3 cells, the next holds 5, and so on, each row centred under the apex. Its height is the number of rows, and it is at least 2.

An **inverse pyramid** is the same shape upside down: the apex is at the bottom, and the rows widen as they go up.

Every cell of a pyramid must be fertile and inside the plot. Two pyramids are different when their apexes or their heights differ, even if they share cells.

Return the number of pyramids plus the number of inverse pyramids.

The picture below shows one of each in the last example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 1000`
- `1 <= m * n <= 10^5`
- `grid[i][j]` is 0 or 1
