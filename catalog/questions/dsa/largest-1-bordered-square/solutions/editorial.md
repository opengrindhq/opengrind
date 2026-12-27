## Check every border

A square is bordered only if all four of its sides are ones. The cells inside don't matter. So a square can fail at one size and work at a larger one, and we can't stop at the first failure.

The simplest way is to try them all. Take each cell as the top-left corner. Try every side longer than the best found so far, and read the four sides of that square.

The picture below does this on the first example. Each step tries one square and writes out its sides. Watch the corner at row 0, column 0. Sides 1 and 2 work, but 3 and 4 each have a `0` on the edge.

<figure data-figure="read-every-edge"></figure>

It is correct, because the only squares it skips are no larger than one already found. But squares that overlap share cells, and each square reads them again. A 100 by 100 grid of zeros has 338,350 squares to try, and reading their edges takes over 30 million reads.

Let `m` be the number of rows, `n` the number of columns and `k` the smaller of the two. Each corner tries up to `k` sides, and each edge has up to `4k` cells. That is O(m · n · k²) time. The four sides written out take O(k) space.

## Count the 1s running from each corner

Look at what a side is: a line of ones that starts at one corner and ends at another. **Two opposite corners touch all four sides**, so counts taken at those two corners settle the whole edge.

The picture below checks one square of side 3 this way. The top-left corner has 3 ones going right and 3 going down. The bottom-right corner has 3 going left and 3 going up.

<figure data-figure="two-corners"></figure>

So we want four counts for every cell: the ones going left, up, right and down from it without a break. We count the cell itself in each.

### Fill the counts

No cell has to walk along its line. If the cell on its left has 2 ones going left, a `1` beside it has 3. Each count is the neighbour's count plus one, and a `0` has count 0.

The neighbour must be counted first. Row by row from the top left, the cells on the left and above are always ready.

<figure data-figure="left-and-up"></figure>

Right and down need the neighbours on the other sides, so a second pass starts at the bottom right. It also saves the smaller of the two counts. That is the longest side a square could have from this corner: beyond it, the top or the left side is broken.

<figure data-figure="right-and-down"></figure>

Saving a count per cell and building the next one from it is called dynamic programming.

### Try the sides

Now go through the corners. From each one, start with the side equal to its limit. The top and left sides are already known to be ones. Look up the opposite corner: if its left and up counts are both at least the side, the square is bordered.

If not, try one shorter. Stop at the first side that works, because shorter ones can't beat it. Stop too when the side is no longer than the best so far.

In the picture below, watch the red cells. They are the part of the far sides that the opposite corner's ones don't reach.

<figure data-figure="opposite-corner"></figure>

Five tries settle this grid, with two look-ups each. Reading every edge took ten tries.

### Why nothing is missed

The largest bordered square has a top-left corner, and its side is within that corner's limit. We try every side from the limit down to the best so far. So we either try that square or already have one as large.

A `1` in the opposite corner is not enough. The first example's side of 4 has ones in both corners, but zeros on its bottom and right sides. Checking only the corner cell there gives 16, but the answer is 9.

### Cost

Filling the counts visits each cell twice, for O(m · n) time. After that, each corner tries at most `k` sides, with two look-ups each. The total is O(m · n · k) time. The five saved grids take O(m · n) space.
