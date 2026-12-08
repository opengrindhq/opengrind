A set of network towers stands on a flat plane. Tower `i` sits at the whole-number point (`towers[i][0]`, `towers[i][1]`) and has a quality of `towers[i][2]`.

A tower reaches a point when the straight-line distance `d` between them is at most `radius`. A tower that does not reach a point adds nothing there.

Each tower that reaches a point gives it a signal of `floor(quality / (1 + d))`, rounded down. The network quality at a point is the sum of the signals from every tower that reaches it.

Return `[x, y]`, a point with whole-number, non-negative coordinates where the network quality is as high as possible. If several points tie for the highest quality, return the one with the smallest `x`, and among those the smallest `y`.

## Constraints

- `1 <= towers.length <= 50`
- `towers[i].length == 3`
- `0 <= towers[i][0], towers[i][1], towers[i][2] <= 50`
- `1 <= radius <= 50`
