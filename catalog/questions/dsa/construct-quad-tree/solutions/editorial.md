## Scan each block, then split

A block becomes a leaf only if all its cells match. One different cell anywhere is enough to split it, and we don't know where that cell is.

So look at them. Take the first cell of the block and compare every other cell with it. If they all match, make a leaf with that value. If one differs, the block is mixed: cut it into four quarters and treat each quarter the same way.

The picture below does this on a grid with three quarters of 1s and one mixed quarter. Each level of blocks has its own copy of the grid. Watch the same cells get read on one level after another.

<figure data-figure="scan"></figure>

This is correct, because it checks the leaf rule exactly as it is written. Checking less is where it breaks. This grid's top-left and bottom-right cells are both 1, but it is not uniform. Code that compares only those two corners returns a single leaf.

### Cost

Here the scans read 31 cells of a grid that has 16. In the worst case, the cell that differs is the last one read in every block. Then each level reads all n² cells, and there are about log₂ n levels. That is O(n² log n) time.

The tree takes O(n²) space, because every cell may end up as its own leaf. The recursion is only about log₂ n calls deep.

## Build the four quarters, then combine

The scan of a big block repeats work its quarters will do anyway. So let the quarters go first.

A block holds one value exactly when its four quarters are all leaves with that same value. So once the quarters are built, we never need to look at the cells again.

Build the four quarters. If all four are leaves and their values match, return one leaf with that value and drop the four. Otherwise return a node that keeps them as its children. A single cell has no quarters, so it is always a leaf.

The picture below runs this on the same grid. It starts when the first four cells are leaves. Watch the four quarters of each block: either they are crossed out and one leaf replaces them, or the block keeps them.

<figure data-figure="combine"></figure>

Solving the smaller parts first and combining their answers is called divide and conquer.

### Why it's correct

If four leaves share a value, every cell of the block holds it, so one leaf is right. If two leaves differ, the block holds both values. If a quarter is not a leaf, that quarter is already mixed, so the whole block is too.

The last case is the easy one to miss. A node with children still has a `val`, and it means nothing. On the test `all-mixed-quarters`, all four quarters are mixed and each has 0 as its filler. Code that compares only the values would return one leaf, 0. So check that all four are leaves first.

### Cost

Each cell is read once, when its one-cell block is built: 16 reads here, not 31. Every bigger block compares only its four quarters, which is constant work. There are about n²/3 bigger blocks, so the time is O(n²).

The tree takes O(n²) space, up to about 4n²/3 nodes. The recursion adds about log₂ n calls.
