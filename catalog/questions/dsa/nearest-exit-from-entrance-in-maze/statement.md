You are given a maze as a grid `maze` with `m` rows and `n` columns. Each cell is either empty, written `.`, or a wall, written `+`. You start at `entrance = [row, col]`, which is always an empty cell.

One step takes you up, down, left or right to the next cell, if that cell is empty. You can't step onto a wall or leave the grid.

An exit is an empty cell on the border: in the first or last row, or in the first or last column. The entrance never counts as an exit, even when it is on the border.

<figure data-figure="question"></figure>

Return the fewest steps from the entrance to an exit. If you can't reach any exit, return `-1`.

## Constraints

- `1 <= m, n <= 100`
- `maze[i][j]` is `.` or `+`
- `entrance.length == 2`
- `0 <= entrance[0] < m` and `0 <= entrance[1] < n`
- `maze[entrance[0]][entrance[1]]` is `.`
