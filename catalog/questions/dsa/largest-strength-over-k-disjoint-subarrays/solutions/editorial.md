## Try every start for the last subarray

Each element can extend a subarray, begin a new one, or be left out. What it is worth depends on which subarray it joins. So we can't find the best sums first and weight them afterwards.

But a subarray's weight depends only on its place in the order. So we can build the answer one subarray at a time. Take the best strength of `j` subarrays chosen from the first few elements. Its newest element has two cases:

- **It is left out.** The best is the same as without it.
- **Subarray `j` ends there.** Then it started somewhere. Before that start, we want the best strength of `j - 1` subarrays.

We don't know the start, so we try them all. Each start keeps a running total, and the newest element times the weight is added to every one.

Step through the picture, which runs `nums = [3, -1, -4, 5]` with `k = 3`. Each row of the grid uses one more subarray. The blue cell is the one the purple cell came from.

<figure data-figure="every-start"></figure>

Some cells can't be filled, because one element can't hold two subarrays. They must hold minus infinity, not 0. A 0 would let the answer use fewer than `k` subarrays. With `[-4]` and `k = 1`, it gives 0 instead of -4.

Every row adds to a total for every start at every element. That is O(n² · k) time and O(n · k) space. With 10,000 elements and `k = 99`, it is about 5 billion additions.

## Track the best open and finished totals for each count

The slow part is adding the same amount to every start. But adding the same amount to all of them never changes which one is ahead.

The picture below follows each start for a single subarray. Watch what happens when a new start joins: it is either ahead of the leader at once, or behind it for good.

<figure data-figure="one-start"></figure>

So one total for each count is enough. Call it the open total: the best when subarray `j` includes the current element. Beside it we keep a finished total: the best when all `j` subarrays have ended. For each element `x` and each count `j`:

1. Extend the open subarray, or begin a new one from the finished total of `j - 1`. Take the larger, and add `x` times the weight.
2. The finished total becomes the open one, if that is larger. Otherwise `x` is left out.

Step through it on the same numbers. The blue box is the one that won.

<figure data-figure="open-finished"></figure>

This is dynamic programming over the position and the number of subarrays. With one subarray it is Kadane's algorithm, the usual way to find the largest subarray sum.

### Why nothing is missed

Two choices with the same count, both open, gain the same from every later element. They also have the same choices later, so the one that is behind can never win. The same holds for two finished choices. So each box may drop everything but its best total.

### The order of the counts

Each box reads only the column to its left, or the open box just above it. So the code keeps one number for each box of a column and writes over it.

That makes the order matter. Count `j` begins from the finished total of `j - 1` before `x`, so go from `k` down to 1. Going up, `x` could end one subarray and begin the next. On `[4, -3, 2, 6, -1]` with `k = 3`, that gives 28 instead of 26.

At the end, read the finished total of exactly `k`. The weights were set for `k` subarrays, so a smaller count is not a valid answer. On `[-5, -1, -7]` with `k = 3`, taking the best of all counts gives 11, but the answer is -20.

### Cost

Each element updates `k` pairs of totals, with constant work for each. That is O(n · k) time, at most a million updates. Only two totals for each count are stored, so it is O(k) space. Totals can reach about 10^15, so use 64-bit integers.
