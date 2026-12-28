## Turn and step

The moves are simple, but the grid changes under the ant. It can come back to a cell and find a different value there. So we can't work out the path from the starting grid. We have to make the moves, one by one, on a grid that changes.

One move has four parts, and their order matters: read the cell, turn, flip the cell, step.

### A turn is one place along a list

The ant faces one of four ways. We could write a rule for each way and each turn, but that is eight rules to get wrong.

Instead, list the ways in the order a right turn visits them: east, south, west, north. Number them 0 to 3 and keep the number in `facing`. Now a right turn adds one, and a left turn takes one away. The ends of the list join up, so we take the result modulo 4.

Taking one away from 0 would give -1. The code adds 3 instead, which lands on the same way and never goes below zero.

Two more lists say what a step does for each way. `dr[facing]` is added to the row, and `dc[facing]` to the column. These are often called direction arrays.

The picture below makes five moves on a grid of zeros. Watch the orange column in the list, then compare the first value read with the last.

<figure data-figure="back-to-start"></figure>

Four left turns bring the ant back to the middle. The first move read 0 there and left a 1 behind, so the fifth move turns right.

### What happens without the flip

Here is the same run with the flip left out. This is the test `revisit-trap`.

<figure data-figure="never-flipped"></figure>

The first four moves match, since each one reads a new cell. The mistake only shows when the ant returns. It would now go round the same four cells forever.

The flip must also hit the right cell. Flip it before `row` and `col` change, or the ant flips the cell it steps onto.

### Leaving the grid

After each step, check both the row and the column. If either is outside, return `[-1, -1]` at once. The picture below runs the second example.

<figure data-figure="off-the-edge"></figure>

Checking once, after the loop, is too late. The next move would read a cell that isn't there. In Python it can be worse: row -1 quietly means the last row, so the ant carries on from the bottom. On the test `all-zeros-top` that returns `[0, 1]` instead of `[-1, -1]`.

### Why it's correct

After each pass, the row, the column, `facing` and the grid are exactly what the rules say. The next move needs nothing else. So after `moves` passes, the ant stands where the rules put it.

### Cost

Each move does the same few operations, so the moves take O(moves) time, 100,000 at most. The code works on a copy of the grid, to leave the caller's grid as it was. Making the copy takes O(N²) time and O(N²) space. If changing the input is allowed, the copy can go, and the extra space is O(1).
