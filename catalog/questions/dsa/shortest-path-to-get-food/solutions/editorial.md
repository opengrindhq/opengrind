## Try every path

Walk every route from the start that never revisits a cell, and keep the shortest route that ends on food. This is correct, but the number of routes on an open grid grows very fast, so it only works on tiny grids. Reject it for grids near 200 by 200.

## Breadth-first search from the start

Expand outward from the start one move at a time. Every cell at distance 1 is visited before any cell at distance 2, and so on. Mark a cell as seen the moment you add it to the line, so no cell is added twice. The first food cell that comes off the line is the nearest one, and its distance is the answer. If the line empties first, no food is reachable and the answer is -1.

Take the first example, a 3 by 3 grid with the start in the top left and food in the middle of the right column, with an obstacle in the centre.

| Step | Cell taken off the line | Distance | Cells added |
|---|---|---|---|
| 1 | start (0, 0) | 0 | (0, 1), (1, 0) |
| 2 | (0, 1) | 1 | (0, 2) |
| 3 | (1, 0) | 1 | (2, 0) |
| 4 | (0, 2) | 2 | (1, 2) is food, added at distance 3 |
| 5 | (2, 0) | 2 | (2, 1) |
| 6 | (1, 2) | 3 | food, so the answer is 3 |

Each cell is added once, so the work is proportional to the number of cells: O(m * n) time and O(m * n) space.
