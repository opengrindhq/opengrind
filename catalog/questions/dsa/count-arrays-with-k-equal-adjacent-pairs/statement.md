You get three integers `n`, `m` and `k`. Count the arrays that meet all of these:

- The array has length `n`.
- Every value is an integer from 1 to `m`. Values may repeat.
- Exactly `k` of the `n - 1` pairs of neighbours are equal. A pair is two values side by side, so `[2, 2, 2]` has two equal pairs.

<figure data-figure="question"></figure>

The count can be huge, so return it modulo `10^9 + 7`. If no such array exists, return 0.

## Constraints

- `1 <= n <= 10^5`
- `1 <= m <= 10^5`
- `0 <= k <= n - 1`
