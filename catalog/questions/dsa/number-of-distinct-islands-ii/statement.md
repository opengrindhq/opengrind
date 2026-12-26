You are given a grid with `m` rows and `n` columns. Each cell is `1` for land or `0` for water. An island is a group of land cells joined up, down, left or right. Cells that touch only at a corner are not joined.

Two islands have the same shape when one can be laid exactly onto the other. You may slide it, turn it by quarter turns and flip it into its mirror image, in any mix.

Return the number of different shapes among the islands. If there is no land, return 0.

The picture shows the second example. The L on the left and the J on the right are mirror images, so they are one shape. The zigzag below them is another, so the answer is 2.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 50`
- Each `grid[i][j]` is 0 or 1.
- Every cell on the outer edge of the grid is 0.
