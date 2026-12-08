Two numeric strings, `num1` and `num2`, set the range. Two integers, `min_sum` and `max_sum`, set the band for digit sums.

A whole number `x` is good when both of these hold:

- `num1 <= x <= num2`, where both bounds are included.
- The sum of the digits of `x` is at least `min_sum` and at most `max_sum`.

Return how many good numbers there are, modulo `10^9 + 7`.

## Constraints

- `1 <= num1 <= num2 <= 10^22`, written without leading zeros.
- `1 <= min_sum <= max_sum <= 400`
