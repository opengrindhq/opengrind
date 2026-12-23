You are given a grid of 0s and 1s, where 1 is land and 0 is water. An island is a group of land cells joined up, down, left or right. Cells that touch only at a corner are not joined.

Two islands have the same shape when one can slide exactly onto the other, without turning or flipping it.

Return the number of different shapes among the islands. If there is no land, return 0.

The picture shows the last example. It has three islands but only two shapes, so the answer is 2.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, m <= 500`, where `n` is the number of rows and `m` is the number of columns.
- Every row has the same length.
- Each `grid[i][j]` is 0 or 1.
