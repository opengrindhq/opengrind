## Check every cell

Adding numbers is easy. The work is in knowing which cells count, and not counting one of them twice.

A cell's position tells us. On the first diagonal, the row and the column are the same number. On the second, each row down moves one column left, so the two always add up to `n - 1`.

The simplest way tests every cell for both, and adds it when either holds. The picture below walks the second example.

<figure data-figure="scan"></figure>

The middle cell passes both tests, but the scan visits it once, so it is added once. Nothing needs correcting.

An `n` by `n` grid has n² cells, so this takes O(n²) time and O(1) space. At the limit that is 10,000 cells. It is quick enough, but at most 200 of them count.

## Walk both diagonals

We don't have to search for those cells. Each row holds exactly one cell from each diagonal. In row `i`, they are in column `i` and column `n - 1 - i`. So we can go straight to them and add both.

The picture below does only that. Watch the middle row.

<figure data-figure="counted-twice"></figure>

The total is 23, and the right answer is 18. In row 1, both columns are column 1. The same 5 went in once for each diagonal.

The repair is small: after the last row, take the middle cell away once. The picture below runs the whole method on the fourth example.

<figure data-figure="walk"></figure>

Of the 25 cells, 16 were never read.

### Why one correction is enough

The two cells of a row are the same cell only when `i` equals `n - 1 - i`. That means `2i = n - 1`, which only one row can satisfy, and only when `n` is odd. That row is the middle one.

When `n` is even, no row satisfies it. The picture below shows the diagonals passing each other in the first example.

<figure data-figure="even"></figure>

So the correction must run only for odd sizes. If it ran here as well, it would take away a cell that was counted once, and the sum would be too small.

A grid of one cell is odd too. Its only cell is the middle, added twice and taken away once. Skip the correction there, and `[[100]]` gives 200.

### Cost

Each of the `n` rows costs two reads and one addition, and the correction is one more read. That is O(n) time. Only the running total and a few numbers are kept, so the space is O(1). We can't read fewer cells than the diagonals hold, so O(n) is the best possible.
