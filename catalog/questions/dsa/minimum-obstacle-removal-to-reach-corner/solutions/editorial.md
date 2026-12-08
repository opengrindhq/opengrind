## Scan for the cheapest cell

Give every cell a cost: the fewest walls needed to stand on it. The top-left cell starts at cost 0. Then repeat: look at every cell not yet finished, pick the one with the lowest cost, finish it, and lower its neighbours' costs if this route is cheaper. Stepping onto a wall adds one; stepping onto open ground adds nothing.

This is correct, because the cheapest unfinished cell can never be improved later. Finding it means looking at every cell each time. With `V = m × n` cells that is O(V²) time and O(V) space. At 100,000 cells it is far too slow.

## Zero-one search

Steps onto open ground cost 0 and steps onto walls cost 1. Keep a double-ended queue of cells, starting with the top-left cell. Pop a cell from the front. For each neighbour, if the route through this cell is cheaper, update the neighbour. Push it to the front when the step is onto open ground, and to the back when the step is onto a wall.

The queue always holds cells of cost `k` at the front and cells of cost `k + 1` at the back. So cells come off in order of cost, and each cell changes cost at most twice. Time is O(m × n), and space is O(m × n) for the cost table and the queue.

Take the first example, `[[0,1,0],[1,1,0],[0,1,0]]`. The top-left cell has cost 0. Its two neighbours are walls, so both get cost 1 and go to the back. From there, open ground keeps the cost the same and a wall adds one, and the search carries on until every cell has its final cost:

| Row | Costs |
|---|---|
| 0 | 0 1 1 |
| 1 | 1 2 1 |
| 2 | 1 2 1 |

The bottom-right cell has cost 1, so the answer is 1.
