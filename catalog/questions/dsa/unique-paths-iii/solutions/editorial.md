## Search every walk from the start, marking cells as used

Reaching the finish is easy. Covering every other cell first is hard, and nothing near the start tells us which move ruins that. A walk can go wrong at one cell and only show it several moves later.

So we try every walk. The grid has at most 20 cells and a walk never enters a cell twice, so no walk is longer than 20 cells. That is small enough to try them all.

First count the cells that are not blocked. This is the number a walk must cover. Then start walking, and carry a count of the cells covered so far.

From each cell, try up, down, left and right. A move works only if it stays on the grid, avoids blocked cells, and leads to a cell this walk has not used. Follow one move as far as it goes before trying the next. This is called depth-first search.

Two things end a walk:

- It reaches the finish. It counts as 1 if every cell is covered, and 0 if not. It can't pass through, because the finish must come last.
- It gets stuck with no move left. It counts as 0.

Then step back one cell and try that cell's next move. Before leaving a cell, free it, so a later walk can use it in a different order. Undoing a choice on the way back is called backtracking.

The picture below runs this on the fourth example. Each box of the tree is one cell entered, with how many of the 7 cells are covered. Watch the four cells at the bottom right. The walk that gets stuck uses all four. The walk that counts uses the same four in another order.

<figure data-figure="every-walk"></figure>

### Why the cells must be freed

A mark means "on this walk now", not "seen before". The picture below runs the same search without the line that frees a cell. The stuck walk leaves its marks behind, and the good walk is refused.

<figure data-figure="never-freed"></figure>

### Why the count is right

Two different walks part at some cell, where each takes a different move. The search tries each move from a cell once, so it meets every walk once and never counts one twice. It skips a move only when no valid walk could take it.

Reaching the finish is not enough. On `uncovered-trap`, the grid 1 0 over 0 2, two walks reach the finish and each misses a cell. The answer is 0.

Leave blocked cells out of the total too. A search that counts all 9 cells of the fourth example waits for a walk that can't exist, and returns 0.

### Cost

After the first move, a cell has at most three moves left, since the walk came in through the fourth side. With `c` cells to cover, that is O(3^c) time in the worst case, plus O(m × n) to scan the grid.

Real runs are far smaller, because walks run into the edge and into themselves. The test `corner-to-corner` is an open 4 × 5 grid, and the search enters a cell 8,076 times.

Space is O(m × n) for the marks. The recursion is at most `c` calls deep, which fits inside that.
