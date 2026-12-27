You are given a grid of colored squares with `m` rows and `n` columns. `grid[i][j]` is the color of the square in row `i`, column `j`, counting from 0.

Two squares are neighbors when they share a side: up, down, left or right. A **group** is all the squares of one color that you can reach from each other by stepping between neighbors of that color.

A square is on the **border** of its group when at least one of its four sides leaves the group. That side is off the grid, or its neighbor there has another color.

You are also given a square, at `row` and `col`, and a new `color`. Paint every border square of that square's group with `color`. All other squares keep their colors.

<figure data-figure="question"></figure>

Return the final grid. The new color may be the same as the old one.

## Constraints

- `1 <= m, n <= 50`
- `1 <= grid[i][j], color <= 1000`
- `0 <= row < m`
- `0 <= col < n`
