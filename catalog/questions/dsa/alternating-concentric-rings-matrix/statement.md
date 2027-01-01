Given two integers `n` and `m`, build a grid with `n` rows and `m` columns. Every cell holds either `X` or `0` (the digit zero).

The characters form rings, one inside another:

- The outermost ring, every cell in the first or last row or the first or last column, is all `X`.
- The ring just inside it is all `0`, the next is all `X`, and so on, alternating to the middle.

The innermost ring may be a single cell, a single line of cells, or a block two cells thick.

<figure data-figure="question"></figure>

Return the grid as a list of `n` rows, each a list of `m` characters.

## Constraints

- `1 <= n <= 100`
- `1 <= m <= 100`
