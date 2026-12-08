You start at the origin of an infinite grid and want to reach `target`, a point given as `[x, y]`. Several ghosts also stand on the grid. Ghost `i` starts at `ghosts[i]`, given the same way.

Each turn, you and every ghost move at the same time. Each one may step one square north, east, south or west, or stay where it is. No one can see the others' choices before making their own move.

You escape only if you reach the target before any ghost can reach it. Arriving on a square at the same moment as a ghost does not count as an escape, and that includes the target square.

Return `true` if you can escape no matter how the ghosts move, and `false` otherwise.

## Constraints

- `1 <= ghosts.length <= 100`
- `ghosts[i].length == 2` and `target.length == 2`
- `-10^4 <= ghosts[i][0], ghosts[i][1] <= 10^4`
- `-10^4 <= target[0], target[1] <= 10^4`
- Several ghosts may start on the same square.
