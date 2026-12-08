A square grid `mat` has `n` rows and `n` columns of positive integers. Reading any row from left to right never goes down, and reading any column from top to bottom never goes down.

Return every one of the `n * n` entries in a single list, ordered from smallest to largest, with repeats kept.

A good solution takes about `n^2 log n` steps and needs only `n` extra slots beyond the list you return. The tests check only the returned list, not time or space.

## Constraints

- `1 <= n <= 100`
- `1 <= mat[i][j] <= 10^5`
