You start at the origin, `[0, 0]`, of an infinite grid. You want to reach `target`, a point given as `[x, y]`. Several ghosts want to catch you. Ghost `i` starts at `ghosts[i]`, also given as `[x, y]`.

You and all the ghosts take turns at the same moment. On each turn, each of you moves one square north, east, south or west, or stays still. You don't know in advance what a ghost will do.

A ghost catches you when it is on your square at the same moment as you. This holds for the target too: if you and a ghost arrive there together, or a ghost is already there, you do not escape.

Return `true` if you can reach the target without being caught, however the ghosts move. Return `false` otherwise.

The picture shows the first example. `G0`, `G1` and `G2` are the ghosts, numbered as in `ghosts`, and `T` is the target.

<figure data-figure="question"></figure>

## Constraints

- `1 <= ghosts.length <= 100`
- `ghosts[i].length == 2` and `target.length == 2`
- `-10^4 <= ghosts[i][0], ghosts[i][1] <= 10^4`
- `-10^4 <= target[0], target[1] <= 10^4`
- Several ghosts may start on the same square.
- The target may be your starting square. You are then already there.
