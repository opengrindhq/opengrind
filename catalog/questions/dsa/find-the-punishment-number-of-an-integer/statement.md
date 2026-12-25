Given a positive integer `n`, check every integer `i` from 1 to `n`. Return the sum of `i * i` over every `i` that passes this test:

The decimal digits of `i * i` can be cut into pieces, in order, so that the pieces add up to exactly `i`.

- Each piece is a run of neighbouring digits, read as one number.
- Every digit must be used.
- The whole square may be one piece.
- A piece may start with 0 and is read by its value, so `05` is 5.

The picture below shows the test for `n = 9`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
