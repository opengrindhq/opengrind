An `m` by `n` grid `mat` holds only `1`s and `0`s. A `1` is a guard at a post, and a `0` is an empty post. In every row, all the `1`s come before all the `0`s.

A row with fewer guards is weaker. When two rows have the same number of guards, the one with the smaller index is weaker.

Return the indices of the `k` weakest rows, from weakest to strongest. Rows are numbered from `0`.

The picture shows the grid of the fourth example, where `k` is `3`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= m, n <= 100`
- `1 <= k <= m`
- Every cell is `0` or `1`, and in each row all the `1`s come before all the `0`s.
