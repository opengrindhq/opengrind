You are given an array `values` of `n` positive integers.

In one operation, you choose two neighbours `values[i]` and `values[i+1]`. The left one becomes `values[i] - values[i+1]` and the right one becomes `values[i] + values[i+1]`. Both use the values from before the operation. You may use the same pair again.

<figure data-figure="question"></figure>

Return the fewest operations that make the greatest common divisor (gcd) of the whole array greater than 1. If it already is, return 0.

Values can become zero or negative. The gcd uses absolute values, and a zero doesn't change it. It is always possible to reach a gcd greater than 1.

## Constraints

- `2 <= values.length <= 10^5`
- `1 <= values[i] <= 10^9`
