An `n` by `n` grid has columns and rows numbered from 1. Building `i` stands at column `xs[i]` and row `ys[i]`. Column numbers grow to the east, and row numbers grow to the north.

A building is covered when all four of these hold:

- another building in its row is somewhere to its west, and another is somewhere to its east
- another building in its column is somewhere to its south, and another is somewhere to its north

They don't have to be in the next cell.

<figure data-figure="question"></figure>

Return the number of covered buildings.

## Constraints

- `2 <= n <= 10^5`
- `1 <= xs.length == ys.length <= 10^5`
- `1 <= xs[i] <= n` and `1 <= ys[i] <= n`
- No two buildings share a cell.
