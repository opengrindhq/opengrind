A walker stands on cell `(sx, sy)` of an infinite grid. Every second, the walker must step to one of the eight cells that touch its current cell, including the diagonal ones. It may visit the same cell many times, but it cannot stay where it is.

<figure data-figure="question"></figure>

Return `true` if the walker can be on cell `(fx, fy)` after exactly `t` seconds, and `false` otherwise. The two cells may be the same.

## Constraints

- `1 <= sx, sy, fx, fy <= 10^9`
- `0 <= t <= 10^9`
