A king has health `n`. Each stab does one of two things to the current health `h`:

- Take 1 away, so the health becomes `h - 1`.
- Choose any way to write `h` as `a * b` with `a >= b > 1`, and set the health to `a`, the larger factor. The two factors may be equal.

A health of 1, or a prime, has no such pair, so there the only stab takes 1 away.

<figure data-figure="question"></figure>

Return the fewest stabs that bring the health to 0.

## Constraints

- `1 <= n <= 1000`
