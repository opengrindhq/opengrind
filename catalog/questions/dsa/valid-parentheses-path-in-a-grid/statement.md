You are given a grid with `m` rows and `n` columns. Each cell holds one bracket, either `(` or `)`.

A path starts at the top-left cell and ends at the bottom-right cell. Each move goes one cell down or one cell right. Reading the brackets on a path in order, first and last cells included, gives a string.

A string is valid when every `(` is closed by a `)` later in the string, and every `)` closes a `(` earlier in it. Each bracket has exactly one partner.

Return `true` if at least one path reads as a valid string, and `false` if none does.

<figure data-figure="question"></figure>

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 100`
- `grid[i][j]` is either `(` or `)`
