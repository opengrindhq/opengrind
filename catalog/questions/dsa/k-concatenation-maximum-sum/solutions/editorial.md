## Try every block

A block may run from one copy into the next, so one copy is not enough to look at. The simplest way is to write the whole long list out and try every block on it.

The picture below does this for `[4, -1, 3]` written out twice. Fix a start, then add one value at a time. Watch the orange cells, the blocks that run into the second copy.

<figure data-figure="every-block"></figure>

It is correct, because no block is skipped, and starting the largest sum at 0 covers the empty block. But the long list can hold 10^10 values. Trying every start with every end takes O((nk)²) time, and the list alone takes O(nk) space.

## Walk every copy once

Two blocks that end at the same value gain the same later values, so only the larger one matters. One sum is enough: the largest sum of a block that ends here. Extend it by the next value. If it falls below zero, restart at 0, the empty block.

This is Kadane's algorithm. The picture below runs it on `[-2, 6, -3]` with `k = 4`, one copy to a row. Watch how each row of sums compares with the row above.

<figure data-figure="every-copy"></figure>

It reads each value once and keeps a few numbers, so it is O(nk) time and O(1) space. That is still 10^10 steps at the limits. Yet the later copies told us nothing new.

## Two copies, plus the middle in bulk

A block touches one copy, two, or more. If it touches three or more, the copies between its two ends are whole. Call them middle copies. Each adds the same amount: the total of one copy. So everything depends on the sign of that total.

### The total is zero or less

The picture below takes a block over three copies and looks at its middle one.

<figure data-figure="drop-middle"></figure>

So the walk over two copies finds the best block.

### The total is above zero

Now every whole copy added is a gain. So any long block can move its start to the first copy and its end to the last, and lose nothing. The best one starts in the first copy, takes all `k - 2` middle copies, and ends in the last. Only its two ends are left to choose. The first copy gives its best suffix, the last few values. The last copy gives its best prefix, the first few. Either may be empty.

The picture below builds that block for `[-2, 6, -3]` and `k = 4`, one part at a time.

<figure data-figure="add-middle"></figure>

### Why nothing is missed

A block that touches one or two copies is found by the walk over two copies. A block that touches more is covered by one of the two cases above. The code takes the larger result, and both are sums of real blocks.

Stopping at two copies whatever the total is the common mistake. The picture below makes it on `[2, -1, 3]` with `k = 3`.

<figure data-figure="stops-early"></figure>

Three details also matter:

- **`k = 1` has no second copy.** The code walks one copy and returns. On `[7]`, two copies would give 14.
- **The empty block counts.** On `[-7]` the answer is 0, not -7.
- **Take the modulo last.** Sums reach 10^14, so keep them in 64-bit integers and compare them before reducing.

### Cost

The total, the prefix and the suffix take one pass over `arr` each, and the walk reads two copies. That is O(n) time, whatever `k` is. Writing the two copies out takes O(n) space.
