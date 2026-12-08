You have an array `values` of `n` integers.

An operation picks two neighbours `values[i]` and `values[i+1]` and replaces them with `values[i] - values[i+1]` and `values[i] + values[i+1]`, in that order. Values can become zero or negative after an operation.

Return the fewest operations needed so that the greatest common divisor of all the values is greater than 1. When taking the gcd, count a negative value by its absolute value. If the gcd is already greater than 1, return 0. It is always possible.

## Constraints

- `2 <= values.length <= 10^5`
- `1 <= values[i] <= 10^9`
