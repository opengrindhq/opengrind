You are given an array `a` of `n` positive integers. Another array `B` starts as `n` zeros.

In one move you pick an index `i` and change `B[i]` to `-a[i]` or to `a[i]`. Each index can be moved at most once. An index you never move stays at 0.

Return the fewest moves that make `B` strictly increasing, so that each value is greater than the one before it. If no choice of moves does that, return -1. An array of one value is already strictly increasing.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a.length <= 10^5`
- `1 <= a[i] <= 10^4`
