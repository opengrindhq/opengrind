## Try every size from the largest down, with prefix sums

A grid holds a lot of squares, and adding up the cells of each one is slow. A 300 by 300 grid has about 9 million squares, and a big one has tens of thousands of cells. Neighbouring squares share most of those cells, so we would add the same numbers again and again.

So store some totals once, before checking any square. For every place in the grid, store the sum of all cells above it and to its left. These totals are called 2D prefix sums.

The picture below builds them for the first example. Watch the pink cells. They are in the total above and in the total to the left, so they are taken away once.

<figure data-figure="build"></figure>

Now any square takes four reads:

- the total down to its bottom-right corner,
- minus the strip above it,
- minus the strip to its left,
- plus the corner, because both strips held it.

That is the same work for a side of 2 and a side of 200. The first row and column of `prefix` are zeros, so a square at the edge needs no special case.

With cheap totals, we can check the squares of the largest side first, then the next side down. The first square that fits gives the answer. The picture below does this on the fourth example, where the threshold is 20. Each step colours the four stored totals like the parts of the grid they hold.

<figure data-figure="largest-first"></figure>

Nothing is missed, because every larger square was checked before we stopped.

### Cost

Building the totals takes O(m × n) time. There are up to `min(m, n)` sides, each with at most m × n squares, and each square takes constant work. So the search is O(m × n × min(m, n)) time. The stored totals take O(m × n) space.

## Binary search the side, checking squares with prefix sums

The walk above learns only one thing from each side: whether it fits. But one side tells us about others.

Take a square that fits, and drop its last row and column. No cell is negative, so the smaller square can't hold more. It fits too.

<figure data-figure="smaller-fits"></figure>

So the sides split once: every side up to the answer fits, and every side above it is too big. When a list splits once like this, we can try the middle and drop one part of it. That is binary search, here on the answer itself.

Keep two ends, `low` and `high`. `low` always fits, and it starts at 0, which stands for no square. No side above `high` fits. Try the side in the middle, `mid`:

- **A square of side `mid` fits.** Smaller sides can't be the answer. Move `low` onto `mid`.
- **Every square of side `mid` is too big.** Larger sides are too big as well. Move `high` to `mid - 1`.

The picture below runs this on the same grid. Watch how much each side settles.

<figure data-figure="halve-sides"></figure>

Only sides 3 and 4 were tried. Sides 1, 2 and 5 were settled without checking a single square.

### Why it's correct

The answer is always between `low` and `high`, both included. Each try keeps it there and makes the range smaller. When the two ends meet, only the answer is left.

Two details break near-misses:

- **At most, not less than.** A square that holds exactly `threshold` fits. On a 2 by 2 grid of 2s with threshold 8, the whole grid fits and the answer is 2. Testing with `<` returns 1.
- **Round `mid` up.** With `low = 1` and `high = 2`, rounding down gives `mid = 1`. If side 1 fits, `low` moves onto 1, where it already was, and the loop never ends.

### Cost

Each try halves the range, so at most about log₂ of `min(m, n)` sides are tried. For a 300 by 300 grid, that is 9 at most instead of up to 300. Each try checks at most m × n squares, so the time is O(m × n × log min(m, n)). The stored totals take O(m × n) space.
