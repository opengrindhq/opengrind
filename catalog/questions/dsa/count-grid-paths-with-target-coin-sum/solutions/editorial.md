## Walk every path

Counting all the paths is easy. Here two paths to the same cell can carry different numbers of coins, and only some of them will finish on exactly `k`.

The plain way is to walk them all. From each cell, try the cell to the right and the cell below, and carry the coins collected so far. At the last cell, compare the total with `k`. A path whose total passes `k` can stop early, because coins are never negative.

The picture below walks a small grid with a target of 4. Watch for two boxes that hold the same cell and the same total.

<figure data-figure="walks"></figure>

Nothing is missed, since every choice is tried at every cell. But the number of paths grows enormously. A 60 by 60 grid has more paths than a 34-digit number can count. The time is O(2^(n + m)). The space is O(n + m), for the longest path of calls.

## Table of coin totals per cell

In the picture, two paths reached the same cell with the same total. From there, both can make the same moves and collect the same coins. So we don't need to know how each one got there. **The cell and the total are all that matter, and one count can stand for every path that shares them.**

Give each cell a strip of boxes, one for each total from 0 to `k`. A box holds how many paths reach that cell with exactly that total.

A path enters a cell from above or from the left. Then it collects this cell's coins. So box `total` is filled from box `total - coins` of those two cells:

`boxes[total] = above[total - coins] + left[total - coins]`

Go row by row, left to right, so both neighbours are filled before they are needed. Working out small answers once and building on them like this is called dynamic programming.

The picture below runs it on the same grid, with each cell's strip standing under its coins. Orange marks the counts that come in and the boxes they land in. A count lands lower by this cell's coins, and counts that land in the same box add up.

<figure data-figure="boxes"></figure>

### Why it's correct

Every path into a cell takes its last step from above or from the left, never both. So adding the two counts misses no path and counts none twice.

Totals above `k` get no box. Coins are never negative, so such a path could never come back down to `k`.

Read only box `k` of the last cell. Adding up the whole strip also counts paths that fall short. In `trap-exact` the target is 8 and both paths collect 7, so that mistake returns 2 and the answer is 0.

Take the modulus at every addition. In `ones-max` the true count has 35 digits, which overflows a 64-bit integer long before the last cell.

### Cost

There are `n × m` cells with `k + 1` boxes each, and each box is one addition. That is O(n × m × k) time, about 1.8 million boxes at the limits.

A cell reads only the row above and its own row, so the code keeps just those two rows. That is O(m × k) space.
