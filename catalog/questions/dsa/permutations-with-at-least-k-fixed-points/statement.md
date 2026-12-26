You are given two integers `n` and `k`. A permutation `arr` of the numbers 0 to `n - 1` holds each of them exactly once. A position `i` is a **fixed point** when `arr[i]` equals `i`.

Count the permutations that have at least `k` fixed points. Return the count modulo 1000000007.

<figure data-figure="question"></figure>

## Constraints

- `4 <= n <= 10^15`
- `max(1, n - 4) <= k <= n`
