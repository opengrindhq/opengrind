A city is laid out as a grid of `m` rows and `n` columns. Each cell holds one street piece, numbered from 1 to 6. A piece opens toward two of the four sides of its cell:

- 1 opens left and right.
- 2 opens up and down.
- 3 opens left and down.
- 4 opens right and down.
- 5 opens left and up.
- 6 opens right and up.

You start in the top-left cell and want to reach the bottom-right cell. You can step from one cell to a neighbouring cell only when the piece in the current cell opens toward that neighbour, and the piece in the neighbour opens back toward the current cell. You may not change any piece.

You may move in any of the four directions, and you may pass through a cell more than once. If the grid has one cell, you are already at the destination.

Return `true` if you can reach the bottom-right cell from the top-left cell, otherwise return `false`.

## Constraints

- `1 <= m, n <= 300`
- `1 <= grid[i][j] <= 6`
