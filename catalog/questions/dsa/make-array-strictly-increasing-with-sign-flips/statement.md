You are given an array `a` of `n` positive integers. Start with an array `B` of `n` zeros.

In one move you pick an index `i` and change `B[i]` to `B[i] - a[i]` or to `B[i] + a[i]`. Each index can be moved at most once, so `B[i]` ends as 0, `-a[i]` or `a[i]`. An index that is never moved stays at 0.

Return the fewest moves needed to make `B` strictly increasing, or -1 if that is impossible.

## Constraints

- `1 <= a.length <= 10^5`
- `1 <= a[i] <= 10^4`
