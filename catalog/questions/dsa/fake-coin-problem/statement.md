There is a hidden array `C` of `n` entries. Each entry is 0 or 1, and exactly one of them is 0.

You are given `prefix_sums`, also of length `n`. The entry `prefix_sums[i]` is the sum of `C[0]` through `C[i]`.

Return the index of the 0 in `C`. Indices start at 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= prefix_sums.length <= 10^5`
- `0 <= prefix_sums[i] <= prefix_sums.length - 1`
- `prefix_sums` always comes from an array `C` with exactly one 0.
