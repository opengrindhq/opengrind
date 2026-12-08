Hidden array C has n entries, the same as the length of `prefix_sums`. Each entry is 0 or 1, and exactly one entry is 0.

You are given `prefix_sums`, where `prefix_sums[i]` is the sum of `C[0]` through `C[i]`. Return the index of the 0 in C.

Indices start at 0.

## Constraints

- `2 <= prefix_sums.length <= 10^5`
- `0 <= prefix_sums[i] <= prefix_sums.length - 1`
- The input always comes from a valid array C with exactly one 0.
