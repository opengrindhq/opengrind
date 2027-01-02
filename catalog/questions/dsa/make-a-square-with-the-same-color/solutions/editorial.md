## Try every change

One change touches up to four squares at once, so it's hard to see which cell to pick. But the grid is tiny. We can simply try them all.

There are nine cells, so there are nine possible changes. Make each one on a fresh copy of the grid. Then look at the four 2 by 2 squares. If any is all one color, the answer is true.

The picture below runs this on the fourth example. Watch the original grid: each cell that didn't help is crossed out.

<figure data-figure="every-change"></figure>

What about making no change at all? We don't need to try it separately. Say a square is already one color. Changing a cell outside that square leaves it as it was, so one of the nine tries still finds it.

This is correct, because no change is skipped. It looks at up to 9 × 4 = 36 squares. The grid never grows, so that is O(1) time, and one copy of the grid is O(1) space. The waste is that we make changes blindly, without asking what a square needs.

## Count the black cells in each square

Turn the question around. Don't ask what a change does to the grid. Ask how many changes one square needs.

A square has four cells. To make it one color, we change the cells of whichever color it has fewer of:

- 0 or 4 black cells: it is already one color, so no change.
- 1 or 3 black cells: one cell is the odd one out, so one change.
- 2 black cells: two of each color, so two changes.

So **a square is out of reach only when it has exactly two black cells**. The answer is true as soon as one square has any other count.

Here is the fourth example again. Watch the small grid of counts: three squares are ruled out before the last one works.

<figure data-figure="count-squares"></figure>

The answer is false only when all four squares are split evenly. The second example is such a grid.

<figure data-figure="no-way"></figure>

### Why it's correct

A 2 by 2 square can start in row 0 or 1 and in column 0 or 1. That makes four squares, and we count every one.

If some square doesn't have two black cells, at most one change finishes it, so true is right. If all four have exactly two, each needs two changes and we have one. So false is right.

Two near misses:

- **Looking only for one or three black cells.** That forgets squares that need no change. In the test `all-black` every square has four black cells, so this version says false. The answer is true.
- **Looking only for mostly black squares.** An all-white square counts as well. The third example has no black cells, and the answer is true.

### Cost

We count four cells in each of four squares, 16 reads at most. That is O(1) time and O(1) space. On a larger grid of `n` by `n` cells, the same loop would take O(n²) time, since there are `(n - 1)²` squares and each still has four cells.
