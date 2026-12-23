## Count every match

One look at one cell tells you about that cell only, and the copies could be anywhere.

The simplest answer is to look at every cell from the front and add one for each copy of `target`. The picture below counts the 8s in the second example.

<figure data-figure="scan"></figure>

No cell is skipped, so the count is right. It would be right on an unsorted array too. But a million values take a million looks. That is O(n) time and O(1) space, and it never uses the fact that `arr` is sorted.

## Find the block's start and end with two searches

Sorted order puts all the copies side by side, in one block. So we don't have to count the copies. We can count two other things and subtract.

First, count the values below 8. Then count the values that are 8 or less. The second count has everything in the first, plus every 8. The difference is the number of 8s. In the picture below, orange marks the values each row counts.

<figure data-figure="subtract"></figure>

Both counts are also positions. If three values are below 8, they fill positions 0, 1 and 2. So the first value that is at least 8 sits at position 3. To count the smaller values, find where they stop.

That is a job for halving. Look at the middle value. If it is too low, everything before it is too low as well. If it is high enough, so is everything after it. Either way, one look settles about half of what is left.

Step through both searches below. In each row, watch the blank cells shrink until orange meets blue.

<figure data-figure="halve"></figure>

Six looks replace the counting. When the middle is an 8, the first search still goes left, because an earlier 8 may be there. That is what separates it from an ordinary binary search, which stops at any copy it meets.

Finding the first value that is at least `x` is called a lower bound search. For integers, "above 8" means "at least 9". So the second search is the same function, called with `target + 1`.

### Why it's correct

During a search, everything before `lo` is known to be below `x`. Everything from `hi` on is known to be at least `x`. When they meet, nothing is unknown, so `lo` is exactly the number of values below `x`.

If every value is below `x`, `hi` never moves and `lo` ends at the array's length. That is still the right count. The test `target-at-end` checks this.

It is tempting to find the first copy and count everything from there to the end. Larger values can follow the block. On the test `mid-run`, that returns 8, but the answer is 4.

### When the target is missing

There is nothing to check. The picture below looks for 5 in `[3, 7, 11]`. Both searches stop at the same position, so the subtraction gives 0.

<figure data-figure="missing"></figure>

### Cost

Each look at least halves the blank cells, so a million values need at most 20 looks in each search. Two searches are still O(log n) time. Only a few positions are kept, so space is O(1).

Finding one copy and walking outwards looks similar, but it can be slow. When every value is the target, the walk visits the whole array, and we are back to O(n).
