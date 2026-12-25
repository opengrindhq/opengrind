You are given an integer `n`. Build a list `values` with `n + 1` values, at indexes 0 to `n`.

- `values[0]` is 0 and `values[1]` is 1. When `n` is 0, the list is just `[0]`.
- For every index `k` from 2 to `n`:
  - if `k` is even, `values[k]` equals `values[k / 2]`;
  - if `k` is odd, `values[k]` equals `values[(k - 1) / 2]` plus `values[(k + 1) / 2]`.

<figure data-figure="question"></figure>

Return the largest value in `values`.

## Constraints

- `0 <= n <= 100`
