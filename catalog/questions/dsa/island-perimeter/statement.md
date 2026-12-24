You are given a grid of 0s and 1s, where 1 is land and 0 is water. Land cells that share a side, up, down, left or right, are joined. All the land forms exactly one island. The island has no lakes: no water is closed in by land.

Each cell is a square with sides of length 1. Everything outside the grid is water.

Return the perimeter of the island: the length of its outline.

The picture shows the first example. Its outline is 10 long.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols <= 100`, and every row has the same length.
- Each `grid[i][j]` is 0 or 1.
- There is exactly one island, so there is at least one land cell.
