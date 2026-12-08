An `n` by `n` grid has columns and rows numbered from 1. Building `i` stands at column `xs[i]` and row `ys[i]`. No two buildings share a cell.

Two buildings are in the same row when their rows match, and in the same column when their columns match. Lower column numbers count as west and higher ones as east. Lower row numbers count as south and higher ones as north.

A building is covered when it has another building somewhere to its west and another somewhere to its east in its row, and another to its north and another to its south in its column.

Return the number of covered buildings.

## Constraints

- `2 <= n <= 10^5`
- `1 <= xs.length == ys.length <= 10^5`
- `1 <= xs[i] <= n` and `1 <= ys[i] <= n`
- Every pair `(xs[i], ys[i])` is different from every other pair.
