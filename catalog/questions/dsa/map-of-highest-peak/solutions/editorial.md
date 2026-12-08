## Measure every land cell to every water cell

Water cells are fixed at zero, and each step to a neighbour changes the height by at most one. So a land cell can be no taller than its number of steps to the nearest water cell. With no obstacles, the steps between two cells are their Manhattan distance, `|i - x| + |j - y|`. Taking the smallest distance to any water cell gives each land cell its best height.

This is correct, but each land cell checks every water cell. With `w` water cells that is O(mn·w) time. The output grid is the only large extra space, so O(mn) space.

## Spread outward from all water cells at once

Start a queue with every water cell at height zero. Pop a cell, and give each unvisited neighbour one more than the cell that reached it. Each land cell is reached first by the nearest water, so it gets exactly its distance to that water.

Neighbours differ by at most one: if a cell is `d` steps from the water, each neighbour is at most `d + 1` steps away, and the ring order gives each cell its exact distance. Every cell reaches the height bound above, so the peak is as tall as it can be.

Walk the second example, `[[0, 1, 0], [0, 0, 0], [0, 0, 0]]`, where the water is at the top middle:

| Step | Cells reached | Height |
|---|---|---|
| 0 | the water cell at row 0, column 1 | 0 |
| 1 | row 0 columns 0 and 2, row 1 column 1 | 1 |
| 2 | row 1 columns 0 and 2, row 2 column 1 | 2 |
| 3 | row 2 columns 0 and 2 | 3 |

The result is `[[1, 0, 1], [2, 1, 2], [3, 2, 3]]`. Its peak of 3 sits in the bottom corners.

Each cell enters the queue once, so O(mn) time and O(mn) space for the queue and the output.
