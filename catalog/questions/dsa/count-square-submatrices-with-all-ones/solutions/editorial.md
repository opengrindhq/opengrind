## Try every square

Blocks overlap. One `1` can sit inside many blocks of different sizes, so counting `1`s is not enough. We need a way to count every block once.

Every block has exactly one top-left cell. So take each cell in turn and grow a block from it: side 1, then side 2, then side 3. Count each block that is all `1`s. Stop at the first one that isn't, or that would leave the grid. A bigger block from the same cell would hold the same `0`, or leave the grid too.

The picture below does this on the third example. Watch the second grid fill with the number of blocks that start at each cell.

<figure data-figure="every-corner"></figure>

It is correct, because every cell gets its turn. But each side reads all the cells of the smaller sides again. For an `m` by `n` grid that is O(m · n · min(m, n)³) time and O(1) space. A 300 by 300 grid of `1`s takes about 80 billion reads, which is far too slow.

## Largest square ending at each cell

Count each block at its bottom-right cell instead. We say the block ends there. By the time we reach that cell, the cells above it and to its left are finished, so we can use what we learned there.

Take a block of side 3. Three of the side 2 blocks inside it matter here. One ends just above its last cell, one just to the left, and one on the diagonal, one up and one left. The picture below shows that the reverse holds too.

<figure data-figure="three-blocks"></figure>

So keep one number for each cell, `best[r][c]`: the side of the largest block that ends there.

- A `0` gets 0, because no block ends at it.
- A `1` in the top row or first column gets 1. Nothing bigger fits.
- Any other `1` gets 1 more than the smallest of its three neighbours: above, left and diagonal.

That number is also a count. If the largest block ending at a cell has side 3, then blocks of side 1, 2 and 3 all end there. So the answer is the sum of all the numbers.

The picture below fills the table. Watch the blue neighbours: they hold the smallest number, and they decide the new one.

<figure data-figure="walk"></figure>

Filling a table from answers already worked out is called dynamic programming.

### Why the smallest is right

Call the smallest neighbour `s`. A block of side `s + 2` ending here would hold a block of side `s + 1` ending at every neighbour. One neighbour doesn't have that, so `s + 1` is the most possible.

It is always reached. Blocks of side `s` end at all three neighbours, and together with this cell they cover a block of side `s + 1`. Each block has one bottom-right cell, so the sum counts it once.

### The traps

The diagonal matters. With a `0` in the centre of a 3 by 3 grid of `1`s, the last cell has 1 above it and 1 to its left. Taking only those two gives it 2, for a block with the `0` in its corner. The total comes out as 9, but the answer is 8.

Runs of `1`s in a row are not squares. A single row of five `1`s holds five blocks, all of side 1. Adding up the runs gives 15.

### The cost

Each cell reads three numbers and writes one, so this is O(m · n) time. The table takes O(m · n) space.
