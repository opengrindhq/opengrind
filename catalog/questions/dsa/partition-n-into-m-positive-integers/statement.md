You get two positive integers, `n` and `m`. Find every way to write `n` as a sum of exactly `m` positive integers, called parts.

A way may use the same part more than once. Two sums with the same parts are the same way, whatever their order: 1 + 4 and 4 + 1 count once.

<figure data-figure="question"></figure>

Return every way once, as a list of its `m` parts. Inside a list, the parts go from small to large, and equal parts may repeat. The lists themselves may come in any order. There is always at least one way, because `m` is never more than `n`.

## Constraints

- `1 <= m <= n <= 40`
