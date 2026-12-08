## Sweep the map until nothing gets cheaper

Walk the open area once, and record the entry cost of every open cell. Each step has a matching step back, so the walk can map the whole region and return to the start. Then treat the map as a plain grid of costs and look for the cheapest route.

One way is to keep sweeping. Start with the start cell at cost 0. On each sweep, look at every mapped cell and lower its neighbours' best costs if the route through it is cheaper. Stop when a whole sweep changes nothing. The answer is right at that point, but a long winding route can need many sweeps. O(V * E) time in the worst case, O(V) space.

## Dijkstra's method over the map

Every cell costs at least 1 to enter, so costs only add up. Keep a queue of cells ordered by their best cost so far. Take the cheapest one, and for each open neighbour, try the route through it. If that is cheaper than the neighbour's best so far, record it and queue it again. The first time a cell is taken from the queue, its cost is final. Stop when the queue is empty. O(V log V) time, O(V) space.

On the first example, `grid = [[1, 2, 9], [1, 1, 1]]`, from `(0, 0)`:

| Cell taken | Best cost so far | Neighbours updated |
|---|---|---|
| `(0, 0)` | 0 | `(0, 1)` to 2, `(1, 0)` to 1 |
| `(1, 0)` | 1 | `(1, 1)` to 2 |
| `(0, 1)` | 2 | `(0, 2)` to 11 |
| `(1, 1)` | 2 | `(1, 2)` to 3 |
| `(1, 2)` | 3 | `(0, 2)` stays at 11, since 3 + 9 = 12 |

The target `(0, 2)` ends at 11. The start cell's value is never added, and the target's value is added once, on the way in.
