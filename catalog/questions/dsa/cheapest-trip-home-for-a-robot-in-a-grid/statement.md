A robot is on a grid with `m` rows and `n` columns. Row 0 is at the top and column 0 is at the left. The robot starts at `start_pos`, given as `[row, column]`. Its home is at `home_pos`, given the same way.

The robot moves one cell at a time: up, down, left or right. It may not leave the grid. Each move has a cost:

- Moving up or down into row `r` costs `row_costs[r]`.
- Moving left or right into column `c` costs `col_costs[c]`.

Return the least total cost for the robot to get home. If it starts at home, the cost is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10^5`, where `m` is the length of `row_costs` and `n` is the length of `col_costs`
- `0 <= row_costs[r], col_costs[c] <= 10^4`
- `start_pos` and `home_pos` each hold exactly two integers
- The start cell and the home cell both lie inside the grid
