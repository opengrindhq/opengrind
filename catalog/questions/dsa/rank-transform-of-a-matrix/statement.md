You are given a grid of integers with `m` rows and `n` columns. Replace each value with its **rank**, an integer that is at least 1. The ranks must follow two rules for any two cells in the same row or the same column:

- The smaller value gets the smaller rank.
- Equal values get equal ranks.

Two cells that share neither a row nor a column have no rule between them, even if their values are equal.

Give every cell the smallest rank these rules allow. Return the ranks as a new grid of the same size.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 500`
- `-10^9 <= matrix[row][col] <= 10^9`
