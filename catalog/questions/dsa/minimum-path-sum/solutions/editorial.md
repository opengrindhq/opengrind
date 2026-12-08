## Try every route

From the top-left cell, a route moves right or down until it reaches the bottom-right cell. Try every choice at every cell, add up the values along each route, and keep the smallest total.

This is correct, and it is easy to follow. But a grid of 200 by 200 has more routes than any computer can list, since each route is a choice of which moves are downs. It passes the small tests and fails the large ones.

## Keep the cheapest totals one row at a time

A cell can only be reached from the cell above it or the cell to its left. So the cheapest route to a cell is its own value plus the cheaper of the two cheapest totals next to it. Work through the grid in reading order, so both of those totals are ready before they are needed.

Keep one row of totals. Before a cell is overwritten, its old value is the total for the cell above, and the cell just written to the left holds the total for the cell to the left. Take the cheaper of the two, add the cell's own value, and store it.

On `[[5, 1], [2, 8]]`, the first row gives totals `5` and `6`. In the second row, the first cell gives `5 + 2 = 7`. The second cell takes the cheaper of the cell above, `6`, and the cell to its left, `7`, then adds `8`: `6 + 8 = 14`. That is the answer.

Each cell is handled once, so the time is O(rows × cols), and only one row of totals is kept, so the space is O(cols).
