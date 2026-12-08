A grid of colored squares has `m` rows and `n` columns. `grid[i][j]` is the color of the square in row `i`, column `j`.

Two squares are neighbors when they share a side: up, down, left or right. A group is a set of squares of one color that can be reached from each other by stepping between neighbors of that color.

A square is on the border of its group when it lies on the outer edge of the grid, or when one of its neighbors is not in the group.

Given a square at `row` and `col` and a new `color`, paint every border square of the group that holds that square with `color`. Squares inside the group keep their colors.

Return the final grid.

## Constraints

- `1 <= m, n <= 50`
- `1 <= grid[i][j], color <= 1000`
- `0 <= row < m`
- `0 <= col < n`
