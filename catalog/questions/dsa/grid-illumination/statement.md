There is a grid of `n` by `n` cells, and every cell starts dark. You are given the positions of lamps that are switched on. A lamp lights its own cell, and every other cell in its row, its column, and both diagonals through it. A position listed more than once still holds one lamp.

You are then given query cells, one after another. For each query cell, answer `1` if it is lit at the moment of the query, and `0` if it is not. Right after answering, switch off every lamp on the query cell and on the eight cells around it. A neighbouring cell counts if it shares a side or a corner with the query cell. Cells outside the grid are ignored.

Return the answers in query order.

## Constraints

- `1 <= n <= 10^9`
- `0 <= lamps.length <= 2 * 10^4`
- `lamps[i].length == 2`, with `0 <= row, col < n`
- `0 <= queries.length <= 2 * 10^4`
- `queries[j].length == 2`, with `0 <= row, col < n`
