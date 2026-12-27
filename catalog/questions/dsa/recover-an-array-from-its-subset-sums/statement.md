A hidden array holds `n` integers. Each subset of its entries has a sum, and the empty subset has the sum `0`. That makes `2^n` subset sums, counting repeats.

You are given `n` and those `2^n` sums, in no particular order.

<figure data-figure="question"></figure>

Return an array of length `n` whose subset sums are exactly the given values, each as many times as it appears in `sums`.

- Entries may be negative, zero or repeated.
- At least one such array always exists. If there are several, return any of them, with its entries in any order.

## Constraints

- `1 <= n <= 15`
- `sums.length == 2^n`
- `-10^4 <= sums[i] <= 10^4`
