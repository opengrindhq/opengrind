You get a `grid` of positive whole numbers with `n` rows and `m` columns.

Return a new grid of the same size. Each cell of the new grid holds the product of every value in `grid` except the one in that same cell, taken modulo 12345. That is the remainder after dividing the product by 12345.

<figure data-figure="question"></figure>

Only the cell itself is left out. Another cell that holds an equal value still counts.

## Constraints

- `1 <= n <= 10^5`
- `1 <= m <= 10^5`
- `2 <= n * m <= 10^5`
- `1 <= grid[i][j] <= 10^9`
