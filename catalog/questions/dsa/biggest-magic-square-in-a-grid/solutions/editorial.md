## Add up every line of every block

One block is easy to test. The hard part is that a grid holds many blocks, and each one has many lines to add up.

Start with the plain way. A block is magic when all its lines have the same total. So take the first row's total as the target, add up the other lines, and compare. The largest side wins, so try sides from the largest down. The first magic block we meet gives the answer.

The picture below runs this on the fourth example. Watch the totals under the grid: one red total is enough to fail a block.

<figure data-figure="every-line"></figure>

It is correct, because every block larger than the answer is tested. If no block of side 2 or more passes, a single cell gives 1.

But it repeats work. Blocks overlap, so the same cells are added again and again. A block of side `k` has `k²` cells. On a 50 by 50 grid the blocks hold about 11.5 million cells in all. That is O(m · n · min(m, n)³) time, and O(min(m, n)) space for one block's totals.

## Check each size from the largest down

A block only needs the totals of its lines, not its cells. So we want any line's total without adding up the line.

Store totals along each row first. Each entry holds the sum of everything before it in its row.

<figure data-figure="stored-rows"></figure>

Now take the part of a row that lies inside a block. The total at the block's right edge holds that part and everything to its left. The total at the left edge holds only what is to the left. Subtract, and the part is all that remains. These stored sums are called prefix sums.

Columns work the same way, from top to bottom. The picture below checks two blocks. Each line takes two reads and one subtraction, however long it is.

<figure data-figure="two-reads"></figure>

Diagonals are lines too, so they get stored totals of their own. An entry adds one cell to the entry before it on the same diagonal, up and to the left. A fourth set of totals, `down_left`, does this for the diagonals that run the other way.

<figure data-figure="stored-diagonals"></figure>

Now run the search again, from the largest side down. The code compares the two diagonals first, since that takes two subtractions. Watch the small grids: each cell is a block, and most of them are never tested.

<figure data-figure="largest-first"></figure>

### Why it's correct

A block passes only when all its rows, all its columns and both diagonals match one target. That is the definition of a magic square. Every larger block has already failed, so the first block that passes has the largest side.

Two shortcuts break it:

- **Checking only one diagonal.** In the test `anti-diagonal-off`, every row, every column and one diagonal add up to 4. The other diagonal adds up to 6, so the answer is 1, not 3.
- **Growing the side and stopping at the first failure.** The first example has no magic block of side 2, yet the whole grid is magic. A side that fails says nothing about larger sides. So we can't use binary search on the side either.

### Cost

One pass over the grid fills all four sets of totals, which take O(m · n) space. A block of side `k` has `2k + 2` lines, and each costs one subtraction. There are at most `m · n` blocks for each side. Over all sides that is O(m · n · min(m, n)²) time. On a 50 by 50 grid that is at most about 1.2 million subtractions.
