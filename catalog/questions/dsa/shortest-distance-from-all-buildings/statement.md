You are given an `m x n` grid. Each cell holds one of three values:

- `0` is empty land. You can walk on it.
- `1` is a building. You cannot walk through it.
- `2` is an obstacle. You cannot walk through it.

You want to build a house on one empty cell. A house must reach every building, and you want the total walking distance to all of them to be as small as possible. You can move up, down, left and right, one cell at a time, and you can only step onto empty land. The distance from the house to one building is the number of steps on the shortest such walk.

Return the smallest total distance over all empty cells. If no empty cell can reach every building, return `-1`. The grid always contains at least one building.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 50`
- `grid[i][j]` is `0`, `1` or `2`.
- The grid contains at least one `1`.
