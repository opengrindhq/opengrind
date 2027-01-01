You get two numbers, `num1` and `num2`, written as strings because they can be very long. You also get two integers, `min_sum` and `max_sum`.

An integer `x` is good when both of these hold:

- `num1 <= x <= num2`. Both ends are included.
- The sum of the digits of `x` is at least `min_sum` and at most `max_sum`.

<figure data-figure="question"></figure>

Return how many good integers there are, modulo `10^9 + 7`. If there are none, return 0.

## Constraints

- `1 <= num1 <= num2 <= 10^22`, written without leading zeros.
- `1 <= min_sum <= max_sum <= 400`
