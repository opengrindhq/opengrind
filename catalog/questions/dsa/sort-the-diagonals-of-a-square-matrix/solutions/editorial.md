## Sort each diagonal on its own

The grid is stored in rows, but the values to sort lie along slanted lines. Those lines don't all sort the same way either. So for every cell we need two answers: which diagonal is it on, and which order does that diagonal want?

The plain way sorts by swapping. Compare each cell with the one a step down and to the right, and swap the two if they are in the wrong order. Go over the grid again until nothing moves. A value may move back only one place per pass, so a diagonal of `n` cells can need `n` passes. Each pass looks at all `n²` cells, which makes O(n³) time.

It is less work to take a whole diagonal out, sort it, and put it back. For that we must know where each diagonal starts.

### One number answers both questions

One step along a diagonal adds 1 to the row and 1 to the column. The difference, column minus row, doesn't change. So every cell of a diagonal has the same difference, and the next diagonal over has a different one. Call it `d`.

`d` runs from `-(n - 1)` in the bottom-left corner to `n - 1` in the top-right corner. Its sign gives the side:

- Below 0, the diagonal is below the main one. It starts in the first column, at row `-d`.
- At 0, it is the main diagonal, which starts in the top-left corner.
- Above 0, it is above the main one. It starts in the first row, at column `d`.

The picture below walks every diagonal of the fourth example. Watch the list beside the grid: every cell of a diagonal gives the same difference.

<figure data-figure="number"></figure>

### Take out, sort, put back

Now each value of `d` is one small job. Walk the diagonal from its first cell and collect the values. Sort them, largest first when `d <= 0` and smallest first otherwise. Then walk the same cells again and write the sorted values back.

The picture below does this on the same grid. In each step, compare the green cells on the left with the green cells in the result. The values move, but only along their own line.

<figure data-figure="put-back"></figure>

### Why it's correct

Every cell has exactly one column minus row, so it lies on exactly one diagonal. Sorting one diagonal can't disturb another, and once all are done, every cell has its final value. The sign of `d` picks the order the question asks for.

The near miss is the main diagonal. It is easy to write `d < 0` where the code needs `d <= 0`. Then the main diagonal joins the ones above it and comes out backwards. The picture below runs that mistake on a small grid.

<figure data-figure="wrong-side"></figure>

### Cost

Every cell is read once and written once, which is O(n²). A diagonal has at most `n` cells, so sorting all the diagonals takes O(n² log n) time. That is the total.

The result holds `n²` values, so the space is O(n²). The list for one diagonal adds at most `n` more.
