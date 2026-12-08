Two inputs arrive: a whole number `n`, and a 2D array of pairs, `requirements`, in which each pair is `[end_i, cnt_i]`.

An inversion in a sequence is a pair of positions `i < j` where the value at `i` is larger than the value at `j`.

Count the permutations `perm` of the numbers `0` to `n - 1` that satisfy every requirement at once. A requirement `[end_i, cnt_i]` is satisfied when the first `end_i + 1` values of `perm` contain exactly `cnt_i` inversions among themselves.

Return the count modulo `10^9 + 7`.

## Constraints

- `2 <= n <= 300`
- `1 <= requirements.length <= n`
- `requirements[i] = [end_i, cnt_i]`
- `0 <= end_i <= n - 1`
- `0 <= cnt_i <= 400`
- Every `end_i` is different.
- At least one `end_i` equals `n - 1`.
