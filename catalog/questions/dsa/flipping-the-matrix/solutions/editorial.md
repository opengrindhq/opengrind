## Check every cell for each spot

Each flip moves a whole row or column. Fixing one spot of the block seems to disturb the others, so it's hard to know which flips to make.

Trying them all is hopeless. With 256 rows and 256 columns, flipping each at most once already gives 2^512 choices.

So turn the question round. Don't ask which flips to make. Pick one spot of the block, and ask which values could ever land there.

A row flip sends a value to the mirror column and keeps its row. A column flip sends it to the mirror row and keeps its column. In a matrix of side `size`, the mirror of index `i` is `size - 1 - i`. So a value can reach spot `(i, j)` only from row `i` or its mirror, and only from column `j` or its mirror.

The simplest code checks every cell of the matrix for each spot, and keeps the largest value that fits. The picture below does this on the first example. Watch how few cells fit at each step.

<figure data-figure="scan"></figure>

The sum is right, as the next part shows. But there are N² spots, and each one checks 4N² cells. That is O(N⁴) time, over a billion checks when N is 128. It needs O(1) space.

## Best of each quadrant spot

Only four cells ever fit: the spot, its mirror across, its mirror below, and the cell diagonally opposite. There is no need to search for them. We can go straight there.

One doubt is left. Two spots in the same row share that row's flips. Can each of them still get its own best value?

Yes, because flipping a row and a column, then the same two again, undoes almost everything. The picture below brings the 10 to the top-left corner. Watch the other three spots of the block: they end as they began.

<figure data-figure="four-flips"></figure>

The middle of the row was reversed twice, and so was the middle of the column. Only the cell where the two lines cross, and the far end of each line, have changed.

The same four flips work for every spot. Which row and column to use depends on where the best value sits:

- **Diagonally opposite:** flip the spot's row, then the mirror column, then both again.
- **Across, in the same row:** flip the spot's row, then its own column, then both again.
- **Below, in the same column:** flip the spot's column first, then its row, then both again.

Each time, three cells change, and the spot is the only one inside the block. So we can settle the spots one by one, and none spoils another.

That makes the answer a plain sum: for each spot, add the largest of its four values. The code never flips anything. The picture below runs it on the first example.

<figure data-figure="four-cells"></figure>

### Why nothing beats it

No spot can hold more than the largest of its four values, so no block can have a larger sum. The four flips show that every spot can reach that value at the same time. So this sum is both the limit and possible.

A tempting shortcut compares halves: reverse a row if its right half adds up to more, then do the same for columns. On the first example that gives 31, not 34. Row 1 holds 4, 5, 8, 0. Its left half is larger, so the row stays, and the 8 never gets into the block.

### Cost

There are N² spots, and each looks at four cells. That is O(N²) time, and each of the 4N² cells is read once. Only the running total and a few positions are kept, so it takes O(1) space.
