A point is a pair `(x, y)`. From a point `(x, y)`, one move gives either `(x + y, y)` or `(x, x + y)`.

You are given a starting point `(sx, sy)` and a target point `(tx, ty)`. Decide whether some number of moves turns the start into the target. Return `true` if it can, and `false` otherwise. Zero moves are allowed, so a start equal to the target gives `true`.

## Constraints

- `1 <= sx, sy, tx, ty <= 10^9`
