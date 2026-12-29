## Sort every cell by distance

Listing every cell is easy. The hard part is the order: the nearest cells sit all around the center, not in one row or column.

But the distance of any one cell takes a single sum: its row gap plus its column gap. So write every cell down with its distance, then sort the list by that number.

The picture below reads the sorted list for a grid of 2 rows and 3 columns. Follow the tints: cells with the same tint are equally far from the center.

<figure data-figure="sort-list"></figure>

This is correct, and it is short to write. With `n = rows × cols` cells, the sort takes O(n log n) time and the list takes O(n) space.

The sort works by comparing cells with each other. It never uses the fact that the distances are small whole numbers.

## One bucket per distance

How large can a distance get? The farthest two cells in a grid are opposite corners. They are `rows - 1` rows and `cols - 1` columns apart, so no distance is above `rows + cols - 2`.

That is a short range, starting at 0. So make one list, called a bucket, for each distance in it. A cell's distance is then the number of the bucket it belongs in, and no cell has to be compared with another.

The picture below takes the cells in plain row order. Watch the center, `[1, 1]`: it arrives fifth, and still lands in the first bucket.

<figure data-figure="fill"></figure>

Now read the buckets from 0 upward and join them.

<figure data-figure="read"></figure>

Placing items by a small whole number, with no comparisons, is called a bucket sort. It is a close relative of counting sort.

### Why it's correct

Each cell goes into exactly one bucket, so the answer holds every cell once. Buckets are read in rising order, so a nearer cell always comes before a farther one. Inside a bucket every distance is equal, and the question allows any order there.

An empty bucket is fine. It only means that no cell is that far from this center.

### The trap in the distance

It is tempting to take the larger of the two gaps instead of their sum. That would count a diagonal move as one step, and diagonal moves aren't allowed. The picture below runs that mistake on a grid of 2 rows and 2 columns.

<figure data-figure="larger-gap"></figure>

The gaps must also be absolute values. A cell above the center has `r - r_center` below zero, and without the absolute value it seems nearer than the center itself.

### Cost

Every cell goes into a bucket once and comes out once. There are `rows + cols - 1` buckets to read, which is never more than the number of cells. So the time is O(rows × cols).

The buckets hold every cell, so the space is O(rows × cols) too. No solution can beat that time, because the answer itself has `rows × cols` cells to write.
