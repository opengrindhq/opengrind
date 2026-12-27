You are given a grid as a list of rows. A cell is 0 when it is open, 1 when it is a wall and 2 when it is a recharge kiosk. The depot and the customer are cells given as `[row, column]`. Neither is a wall.

A drone starts at the depot with a full battery of `battery` units and `vouchers` swap vouchers.

- **A move** goes one cell up, down, left or right, inside the grid and never into a wall. It costs one unit, so the drone needs at least one unit left to move.
- **Entering a kiosk** fills the battery to full.
- **Spending a voucher** fills the battery to full on any cell. It is not a move. Each voucher works once.

Return the fewest moves needed to reach the customer, or -1 if the drone can't get there. If the depot is the customer's cell, the answer is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, columns <= 30`
- Each cell is 0, 1 or 2.
- `1 <= battery <= 40`
- `0 <= vouchers <= 4`
