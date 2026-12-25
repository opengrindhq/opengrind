## Check every cell

Counting the negatives is easy. The hard part is counting cells you never look at.

Start with the plain way: look at every cell and add one for each value below zero. The picture below does this on the fourth example, one row a step.

<figure data-figure="every-cell"></figure>

Twelve cells are negative, and finding them took 20 looks. It is correct, because no cell is skipped. With `m` rows and `n` columns it takes O(mn) time and O(1) space.

The largest grid has 10,000 cells, so this is fast enough here. But it ignores the order of the values, and that order can save most of the looks.

## Binary search each row

Values never increase along a row. So once a row turns negative, it stays negative to the end. The count for a row depends only on where its negatives start.

Binary search finds that place. Look at the middle of the cells still open:

- **It is negative.** Every cell to its right is negative too. The start is here or further left.
- **It isn't.** No cell to its left is negative. The start is further right.

In the picture below, watch the blue and crossed cells. Those were settled without a look.

<figure data-figure="each-row"></figure>

That took 10 looks instead of 20. Each row takes about log n looks, so the time is O(m log n) and the space is O(1).

Every row still starts from scratch, though. It forgets where the row above turned negative.

## Walk the staircase

The columns are in order too. A cell under a negative cell is also negative, because values never increase going down. So the place where the negatives start can stay put or move left from one row to the next. It never moves right.

That means one marker can serve the whole grid. Start it at the last column of the top row. In each row:

1. While the marker's cell is negative, move the marker left.
2. Every cell right of the marker is now negative. Add how many there are: `cols - 1 - col`.
3. Go down a row and keep the marker where it is.

The picture below runs this. Watch the blue cells: each has a negative right above it, so nobody needs to look at it.

<figure data-figure="walk"></figure>

Eight looks count all twelve negatives. The marker's path only goes left and down, like a flight of stairs, so this is called a staircase walk.

### Why the count is right

Cells right of the marker are negative: the marker passed them in this row, or passed their column in a row above. The marker's own cell is not negative, and values never increase to the right. So nothing to its left is negative either.

### Three traps

- **Adding only the cells passed in this row.** The cells under older negatives count too. On `repeated-negatives` the marker does all its moving in the top row, so this returns 2 when the answer is 6.
- **Running off the grid.** When a whole row is negative, the marker ends at column -1. Check `col >= 0` before reading the cell. The test `all-negative-2x2` pushes the marker off the grid.
- **Counting zero.** Stop on zero, because it isn't negative. On `zero-cells`, a loop that passes zeros returns 4 when the answer is 1.

### Cost

Each look either moves the marker left or ends a row. The marker moves left at most `n` times, and there are `m` rows. That is O(m + n) time: at most 199 looks on a 100 by 100 grid. We keep only the marker and the total, so space is O(1).
