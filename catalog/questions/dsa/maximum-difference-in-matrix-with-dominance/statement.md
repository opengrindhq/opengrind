Consider a square grid `mat` with `N` rows and `N` columns, numbered from 0.

Pick two cells. Call the first one `(a, b)` and the second one `(c, d)`, where the first number is the row and the second is the column, so `mat[a][b]` is the value of the first cell. The pair counts only when `a` is greater than `c` and `b` is greater than `d`, so the first cell lies strictly lower and strictly further right than the second.

For each counted pair, subtract the value of the second cell from the value of the first. Return the largest result you can get.

## Constraints

- `2 <= N <= 100`
- `-10^5 <= mat[i][j] <= 10^5`