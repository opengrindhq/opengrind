You are given a grid of zeros and ones, `grid`, with `m` rows and `n` columns. Rows are numbered from 0.

Choose one or more rows. Let `k` be how many you chose. Your set of rows is balanced when every column holds at most `floor(k / 2)` ones, counting only the chosen rows. `floor` rounds down, so a set of 3 rows allows 1 one in each column.

<figure data-figure="question"></figure>

Return the row numbers of a balanced set, in ascending order. If several sets are balanced, return any one of them. If none is, return an empty list.

Equal rows are still separate rows, each with its own number.

## Constraints

- `1 <= m <= 10^4`
- `1 <= n <= 5`
- Each `grid[i][j]` is 0 or 1.
