## Check every subarray

A run that is over `k` can come back under it, because the numbers can be negative. So we can't stop adding when the sum gets too big.

The simplest way is to try every start. From each one, add numbers to its right until the list ends, and remember the longest run whose sum is at most `k`.

The picture below does this for `nums = [5, -3, 4, -2, 4, -1]` and `k = 2`. The grid has a cell for every run. Each step fills one row.

<figure data-figure="every-start"></figure>

It is correct, because no run is skipped. But 100,000 numbers have about 5 billion runs. That is O(n²) time and O(1) space, which is too slow.

### Why not slide a window?

A common shortcut keeps one window. It grows to the right, and drops numbers from the left while the sum is over `k`. Watch which numbers it drops.

<figure data-figure="window"></figure>

It returns 3, but the answer is 5. Dropping from the left is safe only when no number is negative. Here a later negative number makes room for the numbers it dropped.

## Prefix totals with a sorted search

Keep a running total as we read the list. The total at position `p` adds up every number before `p`, so position 0 has total 0. These are called prefix sums.

Watch the last step below. It reads a run's sum from two totals, with no adding.

<figure data-figure="running-totals"></figure>

So a run's sum is the total at its end minus the total at its start. For a fixed end, a higher start total means a smaller sum.

### Keep only the useful starts

Take two starts, where the later one has a total no higher than the earlier one. The earlier start gives a longer run, and its sum is no bigger. So the later start is never needed.

That leaves only the starts whose total is higher than every total before it. The picture below finds them. It crosses out the whole row of runs for each start it turns down.

<figure data-figure="useful-starts"></figure>

The kept totals only go up. They form a sorted list without any sorting.

### Search once for each end

Say the total is now `total`. A run ending here fits when `total - startTotal <= k`. Turned around, the start's total must be at least `total - k`. The code calls that `target`.

We want the longest run, so we want the earliest kept start that is high enough. The kept totals are sorted, so binary search finds it: check the middle, then throw away half.

In the picture below, watch one column of the grid at each step. The start we find is green. Every start before it is over `k`, and every start after it gives a shorter run. One search settles the column.

<figure data-figure="search"></figure>

### Why nothing is missed

The longest run that fits ends somewhere, and we search at every end. Its start is always a kept one: if it had been turned down, an earlier start would give a longer run that also fits.

The search must accept a total equal to `target`, because a sum of exactly `k` is allowed. With `nums = [3]` and `k = 3`, a search for a strictly higher total returns 0 instead of 1.

### Cost

Each of the `n` ends needs one binary search over at most `n` kept totals. That is O(n log n) time. The two lists of kept starts and totals take O(n) space.
