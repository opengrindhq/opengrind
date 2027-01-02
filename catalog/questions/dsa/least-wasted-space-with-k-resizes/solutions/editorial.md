## Try every split

Each resize can happen at any time and set any size. That looks like far too many choices.

But suppose we already know when the resizes happen. Between two of them the size stays the same. Call those times a **stretch**. Its size must cover its largest need, and anything bigger wastes more at every time in it. So each stretch takes its largest need, and only the resize times are left to choose.

A stretch then wastes its size times its length, minus the sum of its needs. Needs 5, 1 and 1 at size 5 waste 15 − 7 = 8.

The simplest way is to try every end for the first stretch. The times after it are the same question with one resize fewer. Also try never resizing again, and keep the smallest total.

The picture below walks the second example, which allows one resize. Each step moves the resize one time later. The shaded area above the columns is the waste.

<figure data-figure="splits"></figure>

It is correct, because no split is skipped. But `n` times have `n - 1` places to resize, and each is used or not. With enough resizes that is about 2ⁿ splits, and each takes up to O(n) work to measure. So the time is O(2ⁿ · n). The space is O(k) for the call stack.

With more resizes, the same later times also come up again after many different beginnings, and are worked out from scratch each time.

## Table of the first times and the resizes allowed

Look at the last stretch. It wastes the same however the times before it were split. So those earlier times only need their own least waste, and we can work that out once.

Build a grid. Row `r` allows `r` resizes, and column `e` covers the first `e` times. To fill a cell, try every start `s` for the last stretch, which then covers times `s` to `e - 1`. Starting it at any `s` past 0 uses one resize. So the first `s` times get one resize fewer, and their least waste is in the row above, column `s`. Add what the last stretch wastes, and keep the smallest total. This is dynamic programming.

Step through the picture. The orange area is the last stretch, and the blue area is the times before it. The top row of answers allows no resize, and the row below allows one. The arrow starts at the blue box for the earlier times and adds the waste of the orange stretch.

<figure data-figure="fill"></figure>

The last cell compares 23, 20, 17, 14 and 17. Those are the same five totals the first approach found. This time the waste before each last stretch was read from a cell.

### Why nothing is missed

Every split has a last stretch, and the cell tries every start for it. For each start it adds the least waste possible before it. So no split can beat the cell.

Starting at 0 is always tried too. That is one stretch with no resize, so a cell never has to use all its resizes. "At most `k`" needs no extra code.

Two slips are common. The starting size is free, so `k` resizes give `k + 1` stretches and `k + 1` rows. With only `k` rows, `one-size-no-resize` has no row at all. Resizing where the need rises the most also looks right, but needs 2, 1, 1 never rise. With one resize, that rule wastes 1, and the answer is 0.

### Cost

First work out the waste of every stretch. For each start, move the end along and keep the largest need so far. Running sums of `nums` give a stretch's total need in one subtraction. That is O(n²) time and space.

The grid has up to `k + 1` rows of `n` cells, and each cell tries up to `n` starts. That is O(n² · k) time, about 4 million steps at the limits. The code keeps only the row above, so the space stays O(n²), for the stretch wastes.
