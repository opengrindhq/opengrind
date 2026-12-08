You are given a grid `maze` with `m` rows and `n` columns. Each cell is either an empty cell, written `.`, or a wall, written `+`. You are also given `entrance = [row, col]`, the cell where you start. The entrance is always an empty cell.

In one step you can move up, down, left or right to an empty cell next to you. You cannot step onto a wall, and you cannot leave the grid.

An exit is an empty cell on the border of the grid, meaning its row is the first or last row, or its column is the first or last column. The entrance does not count as an exit, even if it is on the border.

Return the fewest steps needed to walk from the entrance to any exit. If no exit can be reached, return `-1`.

## Constraints

- `1 <= m, n <= 100`
- `maze[i][j]` is `.` or `+`
- `entrance.length == 2`
- `0 <= entrance[0] < m` and `0 <= entrance[1] < n`
- The entrance is an empty cell.
