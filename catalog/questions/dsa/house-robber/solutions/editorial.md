## Try every choice

Robbing a shop shuts the shops beside it. So a rich shop can cost more than it brings.

The picture below tries the tempting rule, richest shop first, on `[4, 8, 9, 7]`. Watch what the first pick shuts.

<figure data-figure="richest-first"></figure>

No shop is safe to pick just because it is rich. So we try both choices at every shop. Take it, and jump past the next shop. Or skip it, and move on by one. Keep the larger total.

The next picture does this on the same row. Each box lists the shops still open, and boxes lower down are answered first. Watch for the boxes tinted alike.

<figure data-figure="choices"></figure>

This is correct, because every allowed set of shops is one path down the tree. But 7 alone is worked out three times, in a row of only four shops. Each extra shop multiplies the work by about 1.6, so the time is exponential, within O(2^n). At 100 shops it never finishes. The space is O(n), for the calls waiting on each other.

## Table of best totals

The best total depends only on which shops are open, not on how we got there. So work out each answer once and write it down.

Let in the shops from the left, one at a time. Let `best[k]` be the most coins from the first `k` shops. The newest shop gives two choices:

- **Skip it.** Nothing changes, so the total is `best[k - 1]`.
- **Rob it.** The shop before is shut, so the total is `best[k - 2] + nums[k - 1]`.

The larger one goes in the box. Solving each smaller question once and building on its answer is called dynamic programming.

The picture below fills the boxes for the first example. Watch the two arrows into each new box. The blue box is where the larger total came from.

<figure data-figure="fill"></figure>

### Why nothing is missed

The newest shop is either robbed or skipped, and there is no third way. Both arrows start at boxes already filled with the best for their shops. So the larger of the two is the best for this box too.

Two shops in a row may be skipped, as the first example does. A fixed every-other-shop pattern can't do that. On `[5, 1, 1, 5]` it gets 6, but the answer is 10.

There is one box per shop, and each takes constant work. That is O(n) time and O(n) space.

## Two running totals

Each box reads only the two before it, so the rest of the table is never used again. Two numbers are enough.

Keep `taken`, the best total when the latest shop was robbed, and `skipped`, the best when it was not. A new shop can be robbed only on top of `skipped`. If it is skipped, the larger of the two carries over.

The picture below shows the two totals before and after each shop. The arrow adds the shop's coins. The blue total is the one that carries over.

<figure data-figure="totals"></figure>

The answer is the larger total at the end. Returning `taken` alone would give 7 here, because the best plan skips the last shop.

Both new totals must read the old pair. If `taken` changes first, `skipped` picks up the new value, and the next shop is robbed right after its neighbour. On `[4, 5, 4]` that returns 13, every coin in the row, but the answer is 8.

One pass over the shops is O(n) time. Two numbers are O(1) space.
