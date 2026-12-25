You are given two integers, `num1` and `num2`, neither of them negative. In one operation, you take the smaller number away from the larger:

- If `num1` is at least `num2`, subtract `num2` from `num1`.
- Otherwise, subtract `num1` from `num2`.

Repeat until either number is `0`. Return how many operations that takes. If either number is `0` at the start, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `0 <= num1, num2 <= 10^5`
