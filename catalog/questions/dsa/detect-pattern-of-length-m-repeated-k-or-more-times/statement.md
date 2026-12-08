You are given a list `arr` of positive integers.

Look for a block of `m` values that appears back to back `k` times in a row, with nothing in between. The copies must not overlap. A block that repeats more than `k` times in a row also counts, because it contains `k` back-to-back copies.

Return `true` if such a block exists, and `false` otherwise.

## Constraints

- `2 <= arr.length <= 100`
- `1 <= arr[i] <= 100`
- `1 <= m <= 100`
- `2 <= k <= 100`
