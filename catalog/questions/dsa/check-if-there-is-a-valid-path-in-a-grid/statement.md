A city is laid out as `grid`, with `m` rows and `n` columns. `grid[i][j]` is the street piece in row `i`, column `j`, counting from 0. It is a number from 1 to 6. A piece opens toward two of the four sides of its cell:

- 1 opens left and right.
- 2 opens up and down.
- 3 opens left and down.
- 4 opens right and down.
- 5 opens left and up.
- 6 opens right and up.

You start in the top-left cell and want to reach the bottom-right cell. You can step up, down, left or right to the next cell only when both pieces agree:

- the piece you stand on opens toward that cell, and
- the piece in that cell opens back toward you.

<figure data-figure="question"></figure>

You may pass through a cell more than once, but you may not change any piece. If the grid has one cell, you are already at the destination.

Return `true` if you can reach the bottom-right cell from the top-left cell, otherwise return `false`.

## Constraints

- `1 <= m, n <= 300`
- `1 <= grid[i][j] <= 6`
