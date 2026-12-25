## Try every possible target

All the cells must end at one value, but nobody tells you which. Some grids have no such value at all. Both questions start with what a move can't do.

Adding or subtracting `x` never changes a cell's remainder when you divide it by `x`. So two cells with different remainders can never meet. The picture below checks the third example, where `x` is 2.

<figure data-figure="mismatch"></figure>

When all the remainders match, they no longer matter. Divide each cell by `x` and keep only its **step count**, the number of whole steps that fit. One move changes one step count by exactly 1. The picture below splits up the fourth example, where `x` is 3.

<figure data-figure="to-steps"></figure>

Now pick a target step count. A cell with step count `s` needs `|s - target|` moves to reach it. So we can try every target from the smallest count to the largest, and keep the smallest total. A target outside that range is further from every cell.

<figure data-figure="every-target"></figure>

The best total is 12, at target 2, which is the value 8 in the grid. This is correct, but every target costs a pass over all the cells. With `V` targets and `N` cells that is O(V × N) time. With 10,000 targets and 100,000 cells, it is a billion distances. The step counts take O(N) space.

## Sort the step counts and use the middle one

Look at the totals again: 18, 14, 12, 14, 16. They fall, turn once and rise. We can find the turn without adding anything up.

Lift the target by one. Every cell with a larger count gets one move nearer, and every other cell gets one move further. **So only the number of cells on each side matters, not how far away they are.**

The picture below draws the same six cells as dots, with the target as a line across. At each step, count the dots on blue and the dots on orange.

<figure data-figure="slide"></figure>

The total falls while more dots are on blue, and rises once more are on orange. The turn comes at the middle dots, counting from the bottom. So sort the step counts and take the one at position `N / 2`, rounded down. This middle one is called the median. Then add up the distances to it.

<figure data-figure="add-up"></figure>

### Why no other target is better

Move the target above the middle count. That cell and all those before it get further away, which is more than half of the cells. Move it below instead, and the middle cell and all those after it get further, which is at least half. Either way, the total can't fall.

With an even number of cells there are two middle counts. Every target from one to the other gives the same total, so either will do.

### Two ways to go wrong

The average looks like the centre, but one far-off cell drags it away. On `[[1, 1, 1, 1, 1000]]` with `x = 1`, the average is 200 after rounding down. That costs 1,596 moves, while the target 1 costs 999.

Skipping the sort fails too. Position 3 of the fourth example's unsorted counts holds 8, and that target costs 30 moves instead of 12.

### Cost

Sorting takes O(N log N) time, and the rest is one pass over the cells. The list of step counts takes O(N) space.
