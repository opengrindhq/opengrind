## Measure every group after each step

Filling a cell can start a group, grow one, or join two into one. So a group of size `m` can appear, vanish and appear again. We need the last step that still has one.

The simplest way is to look after every step. Fill the cell, read the row from left to right, and write down the size of each group. If one size is `m`, remember the step. The last step remembered is the answer.

The picture below does this on the second example, where `m` is 2. Watch how much of each line is the same as the line above it.

<figure data-figure="whole-row"></figure>

Two slips are easy here. A group that reaches the end of the row has no empty cell after it, so it must be added once the loop ends. And a group of 3 is not a group of 2, even though it contains two filled cells in a row.

This is correct, because every group is measured after every step. But `n` steps that each read `n` cells take O(n²) time. For 100,000 cells that is 10 billion reads. The row and the sizes take O(n) space.

## Track group sizes at their outer cells

One step fills one cell. Only the groups directly beside that cell can change, so the rest of the row needs no second look.

The new cell joins the group on its left, the group on its right and itself. The new size is `left + right + 1`, where a side with no group counts as 0. So we need just two sizes, and we need them without walking along the groups.

Here is the idea: store each group's size at its two ends. A later cell can only touch a group from outside, so the cell it finds beside it is always an end. That end already holds the size.

After a merge, the far left end is `left` cells before the new cell, and the far right end is `right` cells after it. Write the new size at those two cells and nowhere else.

We also keep a count, `exact`, of the groups that have exactly `m` cells:

- Take one off for each side whose size is `m`, since that group is being absorbed.
- Add one if the merged group has size `m`.
- If `exact` is above 0, this step is the latest so far.

The picture below runs this on the second example. Watch the two orange sizes: they are all that each step writes.

<figure data-figure="group-ends"></figure>

### Why it is correct

Cells inside a group may hold old sizes. That does no harm: every cell beside them is already filled, so no later step looks there. Every size we do read was written when that group last changed.

The count changes exactly when a group of `m` forms or is absorbed. So after each step it is the true number of such groups.

The common mistake is to add to the count and never take off. With `arr = [1, 3, 2]` and `m = 1`, the last step joins everything into one group of 3. The count still remembers the lone cells, so that code returns 3. The answer is 2.

Both sides need their own check. In the second example the last step absorbs two groups of 2 at once. Taking off only one leaves a group that isn't there, and the code returns 5 instead of 4.

### Cost

Each step reads two sizes and writes two, so the time is O(n). The sizes take one number for each cell, plus an always-empty cell at each end of the row, so the space is O(n). Those two extra cells mean the first and last cells need no special case.
