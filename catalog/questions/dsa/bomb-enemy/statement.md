You have an `m` by `n` grid. Each cell is a wall `W`, an enemy `E`, or an empty cell `0`.

You may place one bomb on an empty cell. When it goes off, it kills every enemy in its row and in its column. The blast goes out in all four directions from the bomb and stops at the first wall it meets in each direction. Enemies do not stop the blast.

Return the most enemies that one bomb can kill. If there is no empty cell, return 0.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 500`
- `grid[i][j]` is `W`, `E` or `0`.
