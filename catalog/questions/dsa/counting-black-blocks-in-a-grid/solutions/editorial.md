## Check every block

The answer is about blocks, but the input lists cells. One black cell can sit in several blocks at once, because blocks overlap.

The direct way is to visit every block and count the black cells in it. Put the black cells in a set first, so asking "is this cell black?" takes one lookup. Then each block costs four lookups.

The picture below walks the second example. Watch the grid on the right: each step writes one block's count at the block's top-left corner.

<figure data-figure="every-block"></figure>

No block is skipped, so the answer is right. The trouble is the number of blocks. A grid of 100,000 by 100,000 has almost 10 billion of them, and at most 10,000 of its cells are black. Nearly every block we visit is empty.

That is O(m × n) time. The set of `k` black cells takes O(k) space.

## Count only the blocks that touch a black cell

So start from the black cells instead. Which blocks contain the black cell `[x, y]`? Only those whose top-left corner is that cell, or one step up, left, or both. That makes four corners at most, however large the grid is.

Let each black cell add one to the tally of every block it is in. A block that holds three black cells gets one from each, so its tally ends at 3. The tallies live in a hash map, which stores a number under a key. Here the key names the block's corner. Only blocks that hold a black cell ever get an entry.

Near an edge, some of those corners aren't real. A block must fit inside the grid, so its corner row is from `0` to `m - 2` and its column from `0` to `n - 2`. In the picture below, the second black cell is in the last column, and two of its corners are crossed out.

<figure data-figure="tally-corners"></figure>

### From tallies to the answer

Now read each tally once and count how many blocks have 1, 2, 3 or 4. That leaves the blocks with no black cell. They have no tally, and there may be billions. But we know how many blocks the grid has: `(m - 1) × (n - 1)`. Take away the ones with a tally, and the rest hold nothing.

<figure data-figure="five-counts"></figure>

### Why nothing is missed

A black cell adds to every block that contains it, and to no other block. All the black cells are different, so no cell adds to the same block twice. So each tally is exactly the number of black cells in its block. Every block without a tally holds none.

The trap is the edge check. Row 0 and column 0 are real corners. The picture below runs a check that asks for a corner above 0. The grid is a single block with one black cell, so the answer is `[0, 1, 0, 0, 0]`. This version returns `[1, 0, 0, 0, 0]`.

<figure data-figure="strict-check"></figure>

Large grids bring one more trap. The number of blocks can pass 9 billion, which doesn't fit in a 32-bit integer. Do that multiplication in 64 bits.

### Cost

Each of the `k` black cells tries four corners, so 10,000 black cells make at most 40,000 updates. An update takes constant time on average, so this is O(k) time. There is at most one entry per update, so it is O(k) space. The size of the grid no longer matters.
