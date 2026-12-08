You are given a grid as a list of rows. Each cell holds 0 for an open cell, 1 for a wall, or 2 for a recharge kiosk. The depot and the customer cell are given as [row, column] and are never walls.

You start on the depot with a full battery of `battery` units and `vouchers` swap vouchers. Each move goes one cell up, down, left or right. A move can't enter a wall or leave the grid. It costs one unit of battery, so you need at least one unit left to make it. Entering a kiosk fills the battery back to full.

At any cell you can spend one voucher. That fills the battery to full and takes no move. You can spend at most `vouchers` vouchers in total.

Return the fewest moves needed to reach the customer cell, or -1 if it can't be reached.

## Constraints

- `1 <= rows, columns <= 30`
- each cell is 0, 1 or 2
- `1 <= battery <= 40`
- `0 <= vouchers <= 4`
