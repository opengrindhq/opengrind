You are given `a` balls of type A, `b` balls of type B and `c` balls of type C. Set out all of them in one row. The row is good when no ball sits directly beside a ball of its own type.

Balls of one type look the same, so two rows with the same sequence of types count once.

<figure data-figure="question"></figure>

Return how many good rows there are, or 0 if there are none. The answer can be larger than a 32-bit integer.

## Constraints

- `0 <= a, b, c <= 15`
- `a + b + c >= 1`
