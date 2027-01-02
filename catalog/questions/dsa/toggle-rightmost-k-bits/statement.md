You are given an integer `n` and a count `k`. Write `n` in binary. Toggle its rightmost `k` bits: each 0 among them becomes 1, and each 1 becomes 0. All the other bits stay as they are.

The rightmost bit is the one worth 1. Every position above the top bit of `n`, its leftmost 1, counts as a 0. So it is toggled too when `k` reaches it.

Return the integer that results. The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^9`
- `1 <= k <= 31`
