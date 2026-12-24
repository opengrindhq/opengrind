You have a grid with `m` rows and `n` columns. Each cell is a wall `W`, an enemy `E`, or empty, written `0`.

You may place one bomb, on an empty cell. When it goes off, its blast runs left, right, up and down from the bomb. In each direction it goes on until the first wall or the edge of the grid. Enemies don't stop it. Every enemy the blast reaches is killed.

The picture below shows the first example.

<figure data-figure="question"></figure>

Return the most enemies one bomb can kill. If the grid has no empty cell, return 0.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 500`
- `grid[i][j]` is `W`, `E` or `0`.
