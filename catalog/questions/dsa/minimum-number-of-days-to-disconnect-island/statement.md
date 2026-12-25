You are given a grid with `m` rows and `n` columns. Each cell holds 1 for land or 0 for water.

An island is a group of land cells joined through shared sides: up, down, left or right. Cells that touch only at a corner do not connect.

The grid is connected when it holds exactly one island. Any other count, zero islands or two or more, means the grid is disconnected.

On each day you may turn one land cell into water, and it stays water. Return the fewest days needed to make the grid disconnected. If it is disconnected already, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 30`
- Every cell is 0 or 1.
