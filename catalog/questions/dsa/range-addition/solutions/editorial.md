## Add to each cell

One update is easy to apply. The trouble is that a range can cover the whole row, and there can be thousands of updates.

Start with the direct way. Take the updates one by one, and add `inc` to every cell from `start` to `end`.

The picture below runs this on the fourth example, `updates = [[1, 3, 2], [2, 5, 3], [4, 4, -1]]` with 6 cells. Each blue cell is one write. Watch how the number of writes follows the width of the range.

<figure data-figure="write-every-cell"></figure>

It does exactly what the question says, so it is correct. But 10,000 updates over 100,000 cells can need a billion writes. That is O(k × n) time, for `k` updates and `n` cells. Apart from the row we return, it takes O(1) space.

## Difference array

Every cell in a range gets the same amount. So, reading from left to right, an update matters in only two places: where it switches on, and where it switches off. Everything between is a repeat.

So don't write the values yet. Write the changes. Keep an array `diff`, where each box says how much a cell differs from the cell before it. For each update, add `inc` at `start` and take it away at `end + 1`, the first cell past the range.

The picture below does this for the same three updates. Watch the last step, where one range has just ended and another starts at the same cell.

<figure data-figure="two-writes"></figure>

Box 4 needs both changes: −2 and −1 make −3. That is why we add to a box and never overwrite it.

Now turn the changes back into values. Walk the row with a running total that starts at 0, and add one box at each cell. The total is the value of that cell.

<figure data-figure="add-up"></figure>

The totals are 0, 2, 5, 5, 2, 3, the same row as before. An array of changes like `diff` is called a difference array. The running total over it is a prefix sum: the sum of every box up to this one.

### Why the total is right

Take one update and one cell. Before `start`, the update has added nothing to the total. From `start` to `end`, it has added `inc`. Past `end`, it has added `inc` and taken it away, which makes 0. So the total at a cell counts exactly the updates that cover it.

The order of the updates doesn't matter, because each box is only a sum.

### Where to switch off

`end` itself is still in the range, so the amount must go one cell later. The picture below takes it away at `end` instead, on `updates = [[0, 1, 2]]` with 3 cells. Watch cell 1.

<figure data-figure="off-too-early"></figure>

A range can also end at the last cell, and then `end + 1` is past the row. That is why `diff` has one extra box. We write to it, but never read it.

### Cost

Each update makes two writes, however wide it is. The walk then reads each cell's box once. That is O(n + k) time. The `diff` array has `n + 1` boxes, so it takes O(n) space.
