The king has health `n`. Each stab lowers it. A stab does one of two things:

- Subtract 1 from the current health `H`.
- If `H` can be written as `H1 * H2` with `H1 >= H2 > 1`, set the health to `H1`, the larger factor.

The health must drop on every stab. Return the fewest stabs needed to bring the health to 0.

## Constraints

- `1 <= n <= 1000`
