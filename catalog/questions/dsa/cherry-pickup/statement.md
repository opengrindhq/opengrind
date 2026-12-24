You are given an `n` by `n` grid of integers, a field of cherries and thorns. Each cell holds one of three values:

- `0` is empty ground.
- `1` is a cherry. Walking over it picks it and leaves the cell empty.
- `-1` is a thorn. You may not step on it.

You make one round trip. Start in the top-left cell and go to the bottom-right cell, moving one cell right or down at a time. Then go back to the top-left cell, moving one cell left or up at a time. The starting cell counts as walked over.

The way back may cross cells you used on the way out, but a cherry you already picked is gone.

Return the most cherries one round trip can pick. If thorns block every trip, return 0.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 50`. When `n` is 1, the trip has no moves.
- `grid[i][j]` is `-1`, `0` or `1`.
- The top-left and bottom-right cells are not thorns.
