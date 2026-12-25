Start from a positive integer `x` and repeat one rule until you reach `1`:

- if `x` is even, halve it;
- if `x` is odd, replace it with `3 * x + 1`.

The **power** of `x` is the number of steps this takes. The power of `1` is `0`. Every number in the allowed range reaches `1`.

You are given three integers `lo`, `hi` and `k`. Sort the integers from `lo` to `hi`, both included, by power, smallest first. When two have the same power, the smaller integer comes first.

Return the integer at position `k` of that order. Positions start at `1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= lo <= hi <= 1000`
- `1 <= k <= hi - lo + 1`
