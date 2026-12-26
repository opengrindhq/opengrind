You are given two positive integers, `num` and `k`.

A piece is `k` digits of `num` that sit next to each other, read as one number. A piece may start with zeros: `05` is the number 5.

A piece counts when both of these hold:

- it is not zero
- it divides `num` evenly, with no remainder

Every position counts on its own, so the same piece at two positions can count twice.

Return how many pieces count. This is the k-beauty of `num`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num <= 10^9`
- `1 <= k <= the number of digits in num`
