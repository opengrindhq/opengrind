You are given a square grid with `n` rows and `n` columns. Each cell holds either a positive integer or `-1`, which marks a blocked cell.

Two open cells are joined when you can walk between them by steps up, down, left or right through open cells only. Blocked cells never join anything.

The remoteness of an open cell is the sum of the values of all open cells that cannot be reached from it. The remoteness of a blocked cell is 0.

Return the sum of the remoteness over all cells of the grid.

## Constraints

- `1 <= n <= 200`
- each `grid[i][j]` is `-1` or an integer from `1` to `10^4`
