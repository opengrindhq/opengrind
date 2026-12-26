Given a positive integer `n`, add up `(i mod j) + (j mod i)` over every pair `i` and `j` with `1 <= i <= n` and `1 <= j <= n`. Here `x mod y` is the remainder when `x` is divided by `y`.

Pairs are ordered, so `(1, 2)` and `(2, 1)` both count, and `i = j` is allowed. Return the total modulo `10^9 + 7`.

The picture below shows all nine pairs for the first example, where `n = 3`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 200000`
- Your solution must handle `n = 200000` quickly.
