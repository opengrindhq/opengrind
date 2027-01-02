## Scan each cell's diagonal

Each answer needs two counts, and the cells to count are different for every cell. The simplest way is to take the cells one at a time.

From the cell, walk up and left to the edge and put each value into a set. A set keeps one copy of each value, so its size is the number of distinct values. Walk down and right with a second set. The answer is the difference of the two sizes.

The picture below does this on the last example. Blue cells are above the orange one, green cells are below it.

<figure data-figure="each-cell"></figure>

Look at the long diagonal: 4, 4, 9. Its bottom cell has two cells above it, and both hold 4. That is one distinct value, so the answer is 1. Counting cells instead gives 2, which is the mistake `repeat-on-diagonal` catches.

Each cell reads its whole diagonal, which has at most `min(m, n)` cells. That is O(m · n · min(m, n)) time. The two sets hold at most one diagonal, so the extra space is O(min(m, n)). On a 50 × 50 grid this is quick enough. But cells on the same diagonal keep reading the same values.

## Walk each diagonal once

Move one cell down a diagonal. The side above gains exactly one cell: the one we just left. So there is no need to read that side again. Keep one set of the values seen, and its size is the count.

The order matters. At each cell, write down the set's size first, then add the cell's own value. The cell must not count itself.

The picture below walks every diagonal from its top end. Watch the second 4: it is already in the set, so the set does not grow.

<figure data-figure="walk-down"></figure>

That gives `above`, but not the other side. At the top of a diagonal, we can't know what is still to come. So walk the same diagonal again from its bottom end. What lay ahead is now what we have already seen.

Empty the set before this second walk. Otherwise it still holds the values from the first one, and counts come out too high.

<figure data-figure="walk-up"></figure>

Counts kept from one end are often called a prefix pass, and from the other end a suffix pass. Now every cell has both counts, so subtract them.

<figure data-figure="gaps"></figure>

### Why it's correct

When the walk down reaches a cell, the set holds the values of the cells above it on this diagonal, and no others. The walk up does the same for the cells below. Every cell lies on exactly one diagonal, so each answer is written once.

Diagonals start in the top row or the left column. The corner cell is in both, so list it only once.

### Cost

Each cell is added to its diagonal's list, visited by both walks, and subtracted once. That is constant work for each cell, so O(m · n) time.

The lists and the set hold one diagonal at a time, at most `min(m, n)` cells. The list of starting cells has `m + n - 1` entries, so the extra space is O(m + n), besides the answer.
