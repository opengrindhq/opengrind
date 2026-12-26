Give each lowercase letter a value equal to its place in the alphabet: `a` is 1, `b` is 2, up to `z` at 26. A string's numeric value is the sum of its letters' values. For example, `abe` has the value 1 + 2 + 5 = 8.

Given two integers `n` and `k`, return the smallest string that has exactly `n` lowercase letters and a numeric value of exactly `k`. Smallest means first in dictionary order: of two strings, the one with the earlier letter at the first position where they differ.

<figure data-figure="question"></figure>

The constraints make sure that at least one such string exists.

## Constraints

- `1 <= n <= 10^5`
- `n <= k <= 26 * n`
