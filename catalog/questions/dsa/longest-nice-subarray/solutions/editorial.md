## Check every run from scratch

Two values can clash even when they are far apart. So looking at neighbours is not enough: every pair in a run counts.

The direct answer is to try every start and every end. For each run, compare its values in pairs, and stop at the first clash. Keep the longest run with none. No run is skipped, so the answer is correct.

The picture below does this on the first example. The grid has a cell for every run: its row is the start, its column the end. Each step tests one row. Nice runs turn blue, runs with a clash are crossed out, and a new longest turns green.

<figure data-figure="every-run"></figure>

There are about n²/2 runs, and one run can need up to about 30n comparisons: a value holds at most 30 bits, so at most 30 values get through without a clash. That is O(n³) time at worst, and O(1) space. Real inputs stop earlier, at a clash. But 100,000 values make 5 billion runs, which is already too slow.

Two things are wasted. A run with a clash stays broken however far it stretches. And the same pairs are compared again from every new start.

## Slide a window and keep the bits used so far

In a nice run, each binary place has a `1` in at most one value. That is the insight: one number can hold the bits of the whole run, and each of its `1`s comes from exactly one value.

Call the run we keep the window, and that number `used`. It has a `1` wherever some value in the window has one. For the next value `x`, compute `used & x`. If it is zero, `x` clashes with nothing in the window, and one operation told us so.

If it isn't zero, something has to leave. A run has no gaps, so values can only leave from the left. Take them out one at a time until `x` fits.

The picture below shows the values as rows of bits, with `used` at the bottom. Watch the 4 arrive. Its `1` falls in a place that is already taken, so the column turns red. The 6 leaves, its bits go out of `used`, and the 4 fits.

<figure data-figure="used-bits"></figure>

Taking a value out is `used ^= nums[left]`. XOR switches off exactly the bits that value has. No other value in the window has any of them, so nothing else is lost. Adding `x` is `used |= x`.

The next picture runs the same code on the grid of runs. Now each step settles a whole column: every run with the same end.

<figure data-figure="window"></figure>

This technique is called a sliding window, and a number used as a set of bits is called a bit mask.

### Why nothing is missed

For each end, the window reaches as far left as it can. A run that starts earlier holds a clash, so it is crossed out. A run that starts later is shorter, so it is grey. The longest nice run for every end gets measured, and the best of those is the answer.

### Two traps

The first is to drop only one value and let `x` in. On `[6, 1, 8, 3, 4, 12, 1]`, the 3 clashes with both the 6 and the 1. Dropping only the 6 leaves a clash inside the window. That code returns 5, but the answer is 3. So repeat until `used & x` is zero.

The second is to restart the window at `x`. On `[1, 2, 1, 4, 8, 16]`, the second 1 clashes only with the first one. The 2 can stay, and it is part of the best run. Restarting returns 4, but the answer is 5.

### Cost

Each value joins the window once and leaves at most once. So there are at most 2n joins and drops, and the time is O(n). We store a few numbers, so the space is O(1).
