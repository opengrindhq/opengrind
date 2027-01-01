A set of network towers stands on a flat plane. Tower `i` is at the point (`towers[i][0]`, `towers[i][1]`) and has a quality of `towers[i][2]`. Two towers may share a point.

A tower reaches a point when the straight-line distance `d` between them is at most `radius`. It then gives that point a signal of `quality / (1 + d)`, rounded down to an integer. A tower that doesn't reach a point gives it nothing.

The network quality at a point is the sum of the signals it gets.

<figure data-figure="question"></figure>

Return `[x, y]`, the point with the highest network quality. Both `x` and `y` must be integers, 0 or more. If several points tie, return the one with the smallest `x`, and among those the smallest `y`.

## Constraints

- `1 <= towers.length <= 50`
- `towers[i].length == 3`
- `0 <= towers[i][0], towers[i][1], towers[i][2] <= 50`
- `1 <= radius <= 50`
