You get a square grid `mat` with `n` rows and `n` columns of positive integers. Values never go down from left to right along a row, or from top to bottom along a column.

Return all `n * n` values in one list, from smallest to largest. Keep repeats: a value in three cells appears three times.

Aim for about `n^2 log n` steps and only `n` extra slots beyond the list you return. The tests check only the returned list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
- `1 <= mat[i][j] <= 10^5`
