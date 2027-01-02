## Compare each line with a reversed copy

A grid has a great many ways to flip its cells. We need the fewest flips, without trying the ways one by one.

The task is really two separate jobs: fix all the rows, or fix all the columns. We can price each job alone, then return the smaller price. And a flip in one row never changes another row, so the price of the rows is a sum, one row at a time.

So take one row. It reads the same both ways when it equals its reversed copy. Make that copy and list the positions where the two differ.

Those positions come in twos. If the first cell differs from the last, the copy disagrees at the first position and again at the last. One flip, at either end, settles both. So a row costs half its differing positions.

The picture below prices the rows of the fourth example. Watch the red positions: there is always an even number of them.

<figure data-figure="reversed-rows"></figure>

The columns go the same way. Here they cost 1 and the rows cost 3, so the answer is 1.

This reads every cell a fixed number of times, so it takes O(m × n) time. It copies one line at a time, which needs O(m + n) space. It also finds every difference twice, only to halve the count.

## Count the mismatched mirror pairs in rows and in columns

Each cell in the left half of a row has one partner: the cell at the same distance from the other end. For column `left`, the partner is at `right = n - 1 - left`. We can compare the two directly, with no copy.

Within the rows, a cell belongs to one pair only, so no flip can fix two pairs. A pair that differs costs exactly one flip, and a pair that agrees costs nothing. **The price of the rows is the number of pairs that differ.**

The picture below walks the pairs of each row. Green pairs agree. Red pairs differ, and the cross marks one cell to flip in each.

<figure data-figure="row-pairs"></figure>

Now price the columns the same way, pairing the top half with the bottom half. Use the grid as given, because we do one job or the other, never both. With an odd number of rows, the middle row has no partner and is never touched.

<figure data-figure="column-pairs"></figure>

The rows cost 3 and the columns cost 1, so the answer is 1.

### Why it can't be fewer

Every pair that differs must have at least one of its cells flipped. The pairs share no cells, so the flips can't be shared either. That many flips are needed, and that many are enough.

### Count each pair once

It is tempting to compare every cell in the row with its partner. Then each pair is met from both ends. On `grid = [[1, 0], [0, 0]]` one flip is enough, but that version returns 2. The picture below shows the second count happening.

<figure data-figure="counted-twice"></figure>

Stopping at `n // 2` avoids it. When `n` is odd, that also skips the middle cell, which is its own mirror image.

### Cost

We make at most one comparison for every two cells in the rows, and the same in the columns, so this is O(m × n) time. Only two counts and a few positions are stored, so it is O(1) space.
