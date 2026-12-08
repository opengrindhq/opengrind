Given three kinds of balls, `a` of type A, `b` of type B and `c` of type C, count the ways to set every ball out in a single row. Each ball is used exactly once.

The only rule is that a ball may not sit directly beside a ball of its own type. Balls of one type cannot be told apart, so two rows count as the same when they show the same sequence of types.

Return how many valid rows exist. If no valid row exists, return 0. The answer can be larger than a 32-bit integer.

## Constraints

- `0 <= a, b, c <= 15`
- `a + b + c >= 1`
