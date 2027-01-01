## Paint the whole inside, one ring at a time

Every ring starts and ends in a different place, so walking along one means four sides and careful corners. Two numbers are all we get, and the grid may be wider than it is tall.

There is a way to avoid the corners. Paint the whole grid `X`. Then step in by one cell on every side and paint all of that block `0`. Step in again and paint `X`. Each new block covers everything except one ring of the block before.

The picture below paints the 5 by 6 example. Watch the orange cells: each is painted now, and again in the next step.

<figure data-figure="paint-over"></figure>

The result is right, because a ring is never touched after the next block starts inside it. The waste is in the middle. Here the three blocks have 30, 12 and 2 cells, so we write 44 times to fill 30 cells. A 100 by 100 grid takes 171,700 writes for its 10,000 cells.

There are about `min(n, m) / 2` blocks, and each can hold up to `n × m` cells. That is O(n × m × min(n, m)) time. The grid we return takes O(n × m) space.

## Ring parity

We can write each cell once if we know its ring before we write. Number the rings from the outside, starting at 0.

Stand on a cell and walk straight out to an edge. Every cell you pass on the shortest way out is on a different ring. So **a cell's ring is the smallest of four counts: the cells above it, below it, to its left and to its right**.

Row `i` has `i` rows above it and `n - 1 - i` below. Column `j` has `j` columns to its left and `m - 1 - j` to its right. No walking is needed.

Even rings hold `X` and odd rings hold `0`. Even or odd is called the ring's parity. The picture below works out all twelve cells of the first example. Watch which count is the smallest, in green.

<figure data-figure="four-counts"></figure>

That grid has only two rings. The next picture runs the same code on the 5 by 6 example, a row at a time, where the third ring goes back to `X`.

<figure data-figure="row-by-row"></figure>

### Why it's correct

Peeling off the outer ring removes one row from the top, one from the bottom, and one column from each side. So every cell left loses exactly one from each of its four counts. A cell is on the outer ring when one count reaches 0. That happens after as many peels as its smallest count.

All four edges matter. Taking the smaller of `i` and `j` counts only from the top and left. The picture below runs that mistake on a 3 by 3 grid.

<figure data-figure="two-edges"></figure>

### Cost

Each cell takes four small sums and one write, so this is O(n × m) time. Any answer must write that many cells, so nothing can be faster by more than a constant. The returned grid takes O(n × m) space, and the work beside it needs only a few numbers.
