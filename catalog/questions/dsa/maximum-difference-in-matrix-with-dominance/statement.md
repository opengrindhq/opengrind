You are given `mat`, a square grid of integers with `N` rows and `N` columns, both numbered from 0.

Pick a first cell `(a, b)` and a second cell `(c, d)`, each written as (row, column). The pair counts only when `a > c` and `b > d`: the first cell is strictly lower and strictly further right than the second.

Return the largest value of `mat[a][b] - mat[c][d]` over all pairs that count. The answer can be negative. At least one pair always counts, because `N` is at least 2.

The picture below shows the first example, with its top-left cell as the second cell.

<figure data-figure="question"></figure>

## Constraints

- `2 <= N <= 100`
- `-10^5 <= mat[i][j] <= 10^5`
- values can repeat
