Given a real number `x` and an integer `n`, return `x` raised to the power `n`: `n` copies of `x` multiplied together.

<figure data-figure="question"></figure>

- If `n` is 0, the answer is 1.
- If `n` is negative, the answer is one over `x` raised to the power `-n`.

The answer is a real number. It is accepted if it is within `0.00001` of the true value.

## Constraints

- `-100.0 < x < 100.0`
- `-2^31 <= n <= 2^31 - 1`
- `x` is not zero, or `n > 0`
- `-10^4 <= x^n <= 10^4`
