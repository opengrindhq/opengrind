A drone flies over a rectangular field of cells. Cell `grid[r][c]` is one of three kinds:
- `0`: open ground, the drone may fly over it.
- `1`: a no-fly cell, the drone may never enter it.
- `2`: a battery swap kiosk.

The drone starts at the top-left cell with a full battery holding `battery` charge. Each move goes one cell up, down, left or right and uses one unit of charge. A move needs at least one unit of charge, but landing with no charge left is fine. The top-left and bottom-right cells are never no-fly cells.

The drone also has `vouchers` swap vouchers. When it lands on a kiosk, it may spend one voucher to replace its battery with a full one, holding `battery` charge again. It can't swap without a voucher, and it may decline a swap. A swap never costs a move.

Return the fewest moves needed to reach the bottom-right cell, the customer. Return -1 if the customer can't be reached.

## Constraints

- `2 <= len(grid) <= 40` and `2 <= len(grid[0]) <= 40`
- each cell is `0`, `1` or `2`
- `1 <= battery <= 30`
- `0 <= vouchers <= 3`
