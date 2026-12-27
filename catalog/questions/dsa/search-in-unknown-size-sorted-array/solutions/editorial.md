## Read from the front

The list is sorted, so you would like to start in the middle. But nobody tells you the length, so you don't know where the middle is.

The simplest way needs no middle. Read index 0, then 1, then 2. Stop at the first value that is not smaller than `k`. If it is `k`, return 1. If it is bigger, every later value is bigger too, so return 0. If the read fails, the list has ended without `k`, so return 0.

The picture below looks for 27 in the fourth example. The box marked "none" is the first index past the end.

<figure data-figure="in-order"></figure>

This is correct, but each read rules out only one index. A list of 100,000 values can take 100,000 reads. That is O(n) time and O(1) space. It also makes little use of the order.

## Double the probe, then halve

One read says more than that. Ask of each index: is its value smaller than `k`? In the picture below, orange means yes and blue means no. Watch what happens to the read that fails.

<figure data-figure="one-read"></figure>

A failed read is not an error to avoid. It means "too far", just as a value bigger than `k` does. So both are blue, and we never need the length. We only need the first blue index, and then one check: does it hold `k`?

### Find a gap that holds the first blue

First read index 0. If it holds `k`, return 1. If it is bigger than `k`, everything is bigger, so return 0.

Otherwise read indexes 1, 2, 4, 8 and so on. Stop at the first blue one. Keep `lo` on the last orange index and `hi` on the one being read. Watch index 3 in the picture below: no read ever lands on it.

<figure data-figure="double"></figure>

Why double, and not step by a fixed amount? Steps of 100 would still take 1,000 reads to cross 100,000 values. Doubling crosses them in 18 reads.

### Halve the gap

Now `lo` is orange and `hi` is blue. That is all a binary search needs. Read the middle of the gap. If it is orange, move `lo` onto it. If it is blue, move `hi` onto it. A failed read here is blue too.

<figure data-figure="halve"></figure>

Doubling to find a range, then binary search inside it, is called exponential search.

### Why it's correct

`lo` always stays orange and `hi` always stays blue. The colour changes only once, so the first blue is after `lo` and no later than `hi`. When they are side by side, it is `hi`.

If `k` is in the list, everything before its first copy is smaller. So that copy is the first blue. If the first blue holds anything else, or its read fails, `k` is not there. The picture below shows such a miss on the second example.

<figure data-figure="not-there"></figure>

### The trap: a probe that lands on k

A value equal to `k` must stop the doubling. The picture below looks for 4 in `[2, 4, 6, 8, 10, 12]` with a version that stops only at a bigger value.

<figure data-figure="jumps-past"></figure>

The test `probe-hits-k` catches this. The fix is to go on only while the value is smaller than `k`.

### Cost

Say the first blue is at index `p`. The doubling stops before `2p`, or at 1, so it takes about log `p` reads. The gap it leaves is never wider than `p`, so halving takes about log `p` more. That is O(log n) time at worst, and less when `k` is near the front.

For 100,000 values it is at most 36 reads. We store only a few numbers, so space is O(1).

On a list as short as the one in the pictures, reading from the front is just as quick. The gain comes with length.
