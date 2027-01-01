## Check every building against every other

A building needs company on four sides, and the others may stand far away. Looking only at the next cells isn't enough.

The simplest way is to take one building and compare it with every other. One in the same row is to its west or its east. One in the same column is to its south or its north. Note which sides get filled. If all four do, the building is covered.

The picture below does this on the fourth example, one building at a time. The blue lines are its row and its column. Watch the grid of sides: one empty side is enough to fail.

<figure data-figure="four-sides"></figure>

This is correct, because every pair is compared. But 100,000 buildings make about 10 billion comparisons. That is O(m²) time for `m` buildings, and O(1) space.

Most of that work repeats. Buildings in the same row scan the same row again and again.

## Row and column extremes

Take a whole row at once. Its westmost building has nothing to its west, and its eastmost has nothing to its east. Both fail. Every building strictly between them has one on each side: those two ends.

<figure data-figure="two-ends"></figure>

So the other buildings in the row never matter. Two numbers settle it: the lowest and the highest `x`. A column is settled the same way, by its lowest and highest `y`.

That gives two passes. The first pass records the ends. Each building can move only the ends of its own row and its own column. Watch building (3, 3): it falls between ends we already have, so it changes nothing.

<figure data-figure="record-ends"></figure>

The second pass tests each building against those ends. It is covered when `row_lo[y] < x < row_hi[y]` and `col_lo[x] < y < col_hi[x]`.

<figure data-figure="test-ends"></figure>

Two buildings pass only half the test. Building (2, 3) is inside its row, but it is the north end of its column. Building (3, 2) is inside its column, but it is the east end of its row. Only (3, 3) passes both, so the answer is 1.

### Why nothing is missed

If a building is strictly between the ends of its row, one end is to its west and the other to its east. If it isn't, it is an end, and no building is beyond an end. So the test is right both ways, and the same holds for columns.

The comparison must be strict. With `<=`, an end counts as being beside itself. On `example-3`, two buildings with no shared line, that mistake returns 2 and the answer is 0.

The starting values matter too. A lowest value that starts at 0 never changes, because every position is at least 1. Then the west and south tests always pass. On `border-only` that returns 5, and the answer is 0. Start the lowest values at `n + 1`.

### Cost

Setting up the four arrays takes O(n) time. Each pass does constant work for each of the `m` buildings. Together that is O(n + m) time. The four arrays hold one value for each row or column, so the space is O(n).
