## Build every array

There are far too many arrays to list, yet we must count exactly those with `k` raises.

Start with the simplest way anyway. Place one value at a time, and try every value from 1 to `m` in each position. Along the way, keep two numbers: the best so far, and how many times it was raised. When the array is full, count it if it has `k` raises.

The picture below builds every array for `n = 2`, `m = 2` and `k = 1`. Watch the last two boxes to appear.

<figure data-figure="every-array"></figure>

No array is skipped, so the count is right. But `n` positions with `m` choices each make `m^n` arrays. For 50 positions and 100 values, that never finishes. Time is O(m^n), and the calls go `n` deep, so space is O(n).

## Count by raise count and largest value

The orange boxes show the waste. The arrays `[2, 1]` and `[2, 2]` differ, but both have best 2 and one raise. Any value placed next does the same thing to both.

So only two numbers matter: how many raises an array has, and its best. We don't need the arrays themselves. Keep a grid with one box for each pair of those numbers, and count the arrays in it.

Now add one value to every array at once. An array ends up with best `v` in one of two ways:

- **It keeps its best.** The best was already `v`, and the new value is 1 to `v`. That is `v` choices for each array in the same box.
- **It raises its best.** The new value is `v` itself, and the old best was smaller. These arrays come from the row above, which has one raise fewer, from every column left of `v`.

The picture below runs `n = 3`, `m = 3` and `k = 2`. Each step fills one purple row of the after grid from two rows of the before grid. Blue is the same row, whose arrays keep their best. Orange is the row above, whose arrays raise it.

<figure data-figure="counts"></figure>

Look at the orange strip under the grids. The sum for best 3 is the sum for best 2 plus one more box. So we carry a running total along the row and never add the same boxes again. Filling a grid of counts like this, one value at a time, is dynamic programming.

### Why nothing is missed

Every array has one best and one raise count, so it sits in exactly one box. Its last value either kept the best or raised it, never both. So each array is counted once. The answer is the sum of row `k` after `n` values.

A tie is where most mistakes happen. A value equal to the best keeps it, so it belongs to the `v` choices. Count it as a raise and `n = 2`, `m = 1`, `k = 1` gives 0. The only array is `[1, 1]`, with one raise, so the answer is 1.

The counts grow fast. Take the remainder at every step, and multiply in 64 bits: `v` times a count can pass what 32 bits hold.

### Cost

For each of the `n` values, we fill `k + 1` rows of `m` boxes. The running total makes each box a constant amount of work, so time is O(n · k · m). At the limits that is about 250,000 boxes. We keep only the grids before and after the current value, so space is O(k · m).
