A point is a pair `(x, y)`. One move turns it into either `(x + y, y)` or `(x, x + y)`.

You are given a start `(sx, sy)` and a target `(tx, ty)`. Return `true` if some number of moves turns the start into the target, and `false` otherwise. Zero moves count, so a start equal to the target gives `true`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sx, sy, tx, ty <= 10^9`
