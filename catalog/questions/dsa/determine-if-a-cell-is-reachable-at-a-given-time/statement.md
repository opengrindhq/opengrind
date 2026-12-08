A walker stands on cell `(sx, sy)` of an infinite grid. Every second, the walker must step to one of the eight cells that touch its current cell, including the diagonal ones. It may visit the same cell many times, but it cannot stay where it is.

Decide whether the walker can stand on cell `(fx, fy)` after exactly `t` seconds.

Return `true` if it can, and `false` otherwise.

## Constraints

- `1 <= sx, sy, fx, fy <= 10^9`
- `0 <= t <= 10^9`
