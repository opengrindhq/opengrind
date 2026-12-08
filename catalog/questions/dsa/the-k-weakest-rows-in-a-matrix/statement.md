An `m` by `n` grid holds only `1`s and `0`s. In every row, the `1`s come first and the `0`s follow. A `1` is a guard standing at a post, and a `0` is an empty post.

Row `i` is weaker than row `j` when row `i` has fewer guards. If both rows have the same number of guards, the row with the smaller index is the weaker one.

Return the indices of the `k` weakest rows, ordered from weakest to strongest.

## Constraints

- `2 <= m, n <= 100`
- `1 <= k <= m`
- Every cell is `0` or `1`, and in each row all the `1`s come before all the `0`s.
