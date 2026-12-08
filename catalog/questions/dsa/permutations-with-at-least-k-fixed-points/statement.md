Given two integers `n` and `k`, count the permutations of the numbers 0 to `n - 1`. A permutation is an array `arr` holding each of those numbers exactly once. A position `i` is a fixed point when `arr[i]` equals `i`.

Count the permutations that have at least `k` fixed points, and return the count modulo 1000000007. A permutation with more than `k` fixed points also counts.

## Constraints

- `4 <= n <= 10^15`
- `max(1, n - 4) <= k <= n`
