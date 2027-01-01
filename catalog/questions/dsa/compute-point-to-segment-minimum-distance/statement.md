A segment is the straight piece between two points, A and B, on a flat plane. A third point, P, lies anywhere on the same plane.

You are given the coordinates as six integers: P is `(px, py)`, A is `(ax, ay)` and B is `(bx, by)`. Return the distance from P to the nearest spot on the segment.

<figure data-figure="question"></figure>

- The ends A and B count as part of the segment.
- The nearest spot may lie anywhere on it, and its coordinates needn't be integers.
- P may lie on the segment. The distance is then `0`.
- A and B may be the same point. Return the distance from P to that point.

Return a floating-point number. An answer within `10^-6` of the exact value, absolute or relative, is accepted.

## Constraints

- `px`, `py`, `ax`, `ay`, `bx` and `by` are integers.
- `-10^4 <= each coordinate <= 10^4`
