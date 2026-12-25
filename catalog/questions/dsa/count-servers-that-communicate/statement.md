`grid` shows a server room from above. A cell holding `1` has a server on it, and a cell holding `0` is empty.

Two servers can communicate when they are in the same row or the same column. They can be any distance apart, and nothing between them blocks the line.

Return the number of servers that can communicate with at least one other server. If there are none, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `grid` has between 1 and 250 rows, and between 1 and 250 columns.
- Every row has the same number of columns.
- Every cell holds `0` or `1`.
