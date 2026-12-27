You are given a grid of cells. Each cell is either a mine, written `x`, or empty, written `.`.

For every empty cell, count the mines among the eight cells that touch it: the ones beside it, above and below it, and the four diagonal ones. Cells off the edge of the grid don't count.

Return a grid of the same size. Mine cells stay `x`. Each empty cell holds its count as a one-character string, such as `3` for three mines around it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows <= 300` and `1 <= cols <= 300`, where `rows` and `cols` are the grid's height and width
- Every cell is `x` or `.`
- Every row has the same length
