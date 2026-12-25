You have a grid with `m` rows and `n` columns. Every cell starts at 0.

You also get `indices`, a list of picks. Each pick is a pair `[r, c]`. It adds 1 to every cell in row `r`, then 1 to every cell in column `c`. So the cell on both gets 1 twice. Rows and columns are numbered from 0.

<figure data-figure="question"></figure>

The same pick can appear more than once, and each time it counts again.

Return how many cells hold an odd number after all the picks.

## Constraints

- `1 <= m, n <= 50`
- `1 <= indices.length <= 100`
- `0 <= indices[i][0] < m`
- `0 <= indices[i][1] < n`
