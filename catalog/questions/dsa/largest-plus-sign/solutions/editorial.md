## Walk out from each cell

A plus sign needs all four arms at once. One arm may have plenty of room while another meets a `0` after a single step. So a long run of ones on its own tells you little.

The simplest way is to try every cell as the centre and grow. Call the four cells `k` steps up, down, left and right of it ring `k`. The centre must hold `1` first. If ring 1 is all ones, the order is at least 2. If ring 2 is too, it is at least 3. Stop at the first ring that has a `0` in it or leaves the grid.

The picture below does this on the first example. It writes out the walk from column 2 in each row. Watch the red ring: one `0` in it is enough to stop the walk.

<figure data-figure="walk-out"></figure>

It is correct, because a bigger plus sign contains every smaller one with the same centre. Once a ring fails, no larger order can fit there.

But neighbouring cells walk over the same ones again and again. On a 500 by 500 grid with one mine in a corner, the walks pass about 21 million rings. That is O(n³) time in the worst case. The grid and the orders take O(n²) space.

## Count the ones in four directions

For one centre, we only need four numbers: how many ones run up, down, left and right from it before a `0` or the edge. We count the centre itself in each of them.

We can get those numbers without walking. If the cell above has 2 ones going up, a `1` below it has 3. **Each count is the neighbour's count plus one**, and a `0` sets it back to 0.

The neighbour must be counted first. Going row by row from the top left, the cells above and on the left are always ready. The picture below fills those two counts. Watch column 2 in row 1: the `0` beside it cuts its left count down to 1.

<figure data-figure="up-and-left"></figure>

Down and right need the neighbours on the other sides. So a second pass starts at the bottom right and goes backwards.

<figure data-figure="down-and-right"></figure>

Now each cell has its four counts. A plus sign of order `k` needs `k` ones in every direction, so its order is the smallest count. The picture below reads them. Blue shows how far each run goes, and orange shows the plus sign that fits.

<figure data-figure="smallest-count"></figure>

In row 1, column 2 has 3 ones going down, but only 1 going up and 1 going left. Its order is 1. The answer, 2, appears in the row below.

Saving a count per cell and building the next one from it is called dynamic programming.

### Why nothing is missed

Every cell gets an order, so every possible centre is tried. The smallest count is exact both ways. All four arms reach that far, and the shortest one can't go any further.

Two slips break this. Leaving out one direction hides a short arm: on `n = 5` with a mine at `[2, 4]`, skipping the right count gives 3, but the answer is 2. Counting only the arms and not the centre lets a mine be the middle: on `n = 3` with a mine at `[1, 1]`, that gives 2, but the answer is 1.

### Cost

Filling the counts and reading them visits each cell a fixed number of times, so this is O(n²) time. The grid, the four counts and the orders each hold `n × n` numbers, so it is O(n²) space.
