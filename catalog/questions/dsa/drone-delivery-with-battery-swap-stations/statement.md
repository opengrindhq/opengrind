A drone flies over a rectangular grid, from the top-left cell to the customer in the bottom-right cell. Each cell `grid[r][c]` is one of three kinds:

- `0`: open ground.
- `1`: a no-fly cell, which the drone may never enter.
- `2`: a battery swap kiosk.

The start and the customer's cell are never no-fly cells.

The drone starts with a full battery, holding `battery` units of charge, and with `vouchers` swap vouchers.

- **A move** goes one cell up, down, left or right, inside the grid. It uses one unit of charge, so the drone needs at least one unit left to move. Landing with none left is fine.
- **A swap** is allowed each time the drone lands on a kiosk. It uses one voucher and fills the battery back to `battery` units. It is not a move, and the drone may decline it.

Return the fewest moves needed to reach the customer, or -1 if the drone can't get there.

<figure data-figure="question"></figure>

## Constraints

- `2 <= len(grid) <= 40` and `2 <= len(grid[0]) <= 40`
- Each cell is `0`, `1` or `2`.
- `1 <= battery <= 30`
- `0 <= vouchers <= 3`
