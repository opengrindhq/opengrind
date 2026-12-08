A grid has `m` rows and `n` columns. Each cell is either land, written `1`, or water, written `0`. Land cells that touch side to side or top to bottom belong to the same island. Cells that touch only at a corner do not join.

Every cell on the outer edge of the grid is water.

Two islands are the same shape when one can be turned into the other. A turn is a quarter, half or three-quarter turn. A flip mirrors the island across a vertical or a horizontal line. Where an island sits on the grid does not matter.

Return how many different shapes the islands make.

## Constraints

- `1 <= m, n <= 50`, where `m` is the number of rows and `n` is the number of columns
- Each value is `0` or `1`
- Every cell on the outer edge of the grid is `0`
