## Try every sequence of moves

The pointer has up to three choices at every step, and most walks never get back to cell 0. We can't tell early which ones will.

So follow them all. From a cell with some steps left, try staying, moving left and moving right. Add up the walks each choice leads to. When no steps are left, the walk counts as 1 if it stands on cell 0, and 0 if not.

The picture below makes 3 steps in a row of 3 cells. Boxes in the last column are finished walks, and the green ones ended on cell 0. Each step starts one more box, in purple.

<figure data-figure="every-walk"></figure>

No walk is missed, because every allowed move is tried. But each extra step can triple the walks. That is O(3^steps) time, hopeless for 500 steps, and O(steps) space for the calls in progress.

## Count every cell of the row at each step

The last step of the picture shows the waste. Two boxes ask about the same cell with the same steps left, so they must give the same answer. How the pointer got there makes no difference.

So we don't need the walks. We need one number for each cell: how many walks stand there now. Before the first step, that is 1 on cell 0.

To make a step, each cell hands its count to the cells its walks can move to. Counts that land on the same cell are added. The picture below does this for the same 3 steps, one purple cell at a time.

<figure data-figure="hand-on"></figure>

Read the old counts and write to a new list. If you change the list you are reading, a walk that moved right is read again and moves twice in one step. On 3 steps and 3 cells, keeping only the 2 useful cells, that gives 13, not 4.

This is dynamic programming: the counts after one step are built from the counts before it. The numbers grow fast, so take the remainder after every addition.

There are `steps` passes over the row, so it takes O(steps · arr_len) time and O(arr_len) space. With 500 steps and a million cells, that is 500 million counts.

## Count only the cells the pointer can return from

Coming home costs one step for each cell. So a walk is lost once it stands on a cell further away than its steps left. The picture below makes 4 steps in a row of 5 cells. It crosses out each cell a walk can't get home from.

<figure data-figure="no-way-home"></figure>

Watch the last two columns. Whenever a walk stands there, the cell is already crossed out. Cell `d` takes `d` steps to reach and `d` more to come back, so it is useful only when `2d` is at most `steps`. The farthest useful cell is `steps // 2`.

So keep the cells from 0 to `steps // 2`, which is `steps // 2 + 1` cells. If the row is shorter than that, keep the whole row. The picture below is the same run on the cells that are left.

<figure data-figure="short-row"></figure>

### Why the answer is still right

Every walk we drop has stepped past `steps // 2`, so it can't end on cell 0. The other counts may come out too small, but only cell 0 is returned.

Two slips are easy to make:

- **One cell too few.** Keeping `steps // 2` cells drops the turning point itself. With 2 steps and 5 cells, right then left is lost, and the answer is 1, not 2.
- **Forgetting the row's end.** With 2 steps and 1 cell, the pointer can only stay. Without the row's length in the limit, the answer is 2, not 1.

### Cost

Each step works on `min(arr_len, steps // 2 + 1)` cells, never more than 251. That is O(steps · min(steps, arr_len)) time and O(min(steps, arr_len)) space. A row of a million cells costs no more than a row of 251.
