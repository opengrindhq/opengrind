## Scan every run

Any `k` values can go, and there are far too many ways to choose them. Removing 500 values from 1,000 can't be tried choice by choice. We need to know which choices are worth trying.

Say we take a value out of the middle, between two values that stay. Its two gaps join into one bigger gap. Now put that value back, and remove a value from one end instead. The same number of values stay.

The picture below does this on the fourth example. Watch the red gap of 3.

<figure data-figure="fill-the-hole"></figure>

**Filling a hole never makes the largest gap bigger.** Every new gap is an old one, or part of an old one. We can repeat this until no holes are left. So some best choice is a run: `n - k` values next to each other in the sorted list, with none missing between them.

There are only `k + 1` runs, because the first value kept can be at positions 0 to `k`. For each run, look at the gaps inside it and note the largest. The answer is the smallest of those.

<figure data-figure="every-run"></figure>

It isn't enough to keep the first run. On `values = [1, 10, 11, 12]` with `k = 1`, dropping the largest value gives 9. Dropping the 1 gives the right answer, 1.

Each run has `n - k - 1` gaps, so this takes O(k × (n - k)) time. For 1,000 values that is about 250,000 reads at most, which is fast enough here. The list of gaps takes O(n) space.

But look at the rows of the grid. Each one reads almost the same gaps as the row above. With a million values, that repeated work would be too slow.

## Sliding maximum over the gaps

The gaps of one run are a window of fixed width over the list of gaps. A run of `m` values has `m - 1` gaps, so the width is `n - k - 1`. The next run slides the window by one: one gap leaves and one comes in.

We want the largest gap in each window without reading it all again.

**A gap can't be the largest again once a later gap is at least as big.** The later gap leaves the window last. So every window still to come that holds the old gap holds the bigger one too.

So drop beaten gaps as soon as they are beaten. The gaps still waiting then go down in size from front to back. The front is always the largest, and when it leaves the window, the next in line takes over.

We add and drop at the back, and let the front go. A list open at both ends is a deque. One kept in falling order is a monotonic deque. It holds positions, not sizes, so we can tell when the front has left.

The picture below steps through the same example. Watch the 3 wait behind the 5, then take over.

<figure data-figure="slide"></figure>

### Why nothing is missed

A gap is dropped for one of two reasons. It has left the window, or a later gap is at least as big. Neither kind can be the largest again, so the largest gap is always still waiting, at the front.

Check the front before reading it. On `values = [3, 9, 9]` with `k = 1`, the window is one gap wide. If the old gap of 6 stays too long, we get 6 for the second run too, but the answer is 0.

### Cost

Each gap goes into the deque once and comes out at most once. That is O(n) time, however long the runs are. The gaps and the deque take O(n) space.
