A square field is given as an `n` by `n` grid. Each cell holds one of three values:

- `0` is empty ground you can walk over.
- `1` is a cherry. Walking over it picks it up, and the cell is empty afterwards.
- `-1` is a thorn. You cannot walk over it.

You start at the top-left cell and must reach the bottom-right cell, moving only right or down. Then you walk back to the top-left cell, moving only left or up. Every cell on both trips must be free of thorns. A cherry is picked the first time you walk over it, so a cell you passed on the way out has no cherry left for the way back.

Return the most cherries you can pick on one round trip. If no trip out and back is possible, return 0. When `n` is 1, the start and the end are the same cell, so the trip is empty and only that cell's cherry, if any, counts.

## Constraints

- `1 <= n <= 50`
- Every cell is `-1`, `0` or `1`.
- The top-left and bottom-right cells are not thorns.
