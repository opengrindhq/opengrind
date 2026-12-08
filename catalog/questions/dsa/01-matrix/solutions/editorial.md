## Spread outward from every zero at once

Put every zero in a queue with distance 0, and mark the other cells as not yet reached. Take cells off the queue in order. Each neighbour that has not been reached gets the taken cell's distance plus one, and joins the back of the queue. Because the queue hands out cells in order of distance, the first zero to reach a cell is its nearest zero. Each cell joins the queue once.

Take `[[1, 0, 1], [1, 1, 1], [0, 1, 1]]`. The two zeros start the queue at distance 0. Their neighbours, `(0,0)`, `(0,2)`, `(1,1)`, `(1,0)` and `(2,1)`, get distance 1. The last two cells, `(1,2)` and `(2,2)`, are reached from a cell at distance 1, so they get distance 2. The result is `[[1, 0, 1], [1, 1, 2], [0, 1, 2]]`.

The time is O(m·n) and the extra space is O(m·n) for the grid and the queue.

A simpler idea is to search outward from each cell until a zero appears. That is correct, but in a long row with a single zero at the far end it repeats a long search for almost every cell, which takes about (m·n) squared steps.
