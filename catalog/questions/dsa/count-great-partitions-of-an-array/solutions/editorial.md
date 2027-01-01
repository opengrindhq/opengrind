## Try every split

Every number has two places to go, so the number of splits doubles with each one. We have to count the great ones without looking at them all.

Start by looking at them all anyway. Put each number in group one or group two, in every possible way. Add up both groups. If the smaller sum reaches `k`, both do, and the split is great.

The picture below does this for `[2, 5, 4]` with `k = 4`, one row for each split.

<figure data-figure="splits"></figure>

Nothing is missed, because every split has its own row. But `n` numbers give 2ⁿ rows, and each row adds up `n` numbers. That is O(2ⁿ · n) time and O(n) space for the two groups. With 1,000 numbers it never finishes.

Look at the rows that don't count, though. Each has one group with a small sum, and `k` is at most 1,000. So there are few short sums to keep track of, even when there are far too many splits.

## Subtract the failing splits

Count the splits that fail, and take them away from all 2ⁿ. A split fails when group one is short of `k`, or when group two is. Each split of the first kind becomes one of the second kind when the groups swap. So we only need to count the splits where group one is short, and double it.

### When doubling is safe

A split with both groups short would be taken away twice. The picture below shows this happening, on `[1, 1]` with `k = 2`.

<figure data-figure="overlap"></figure>

If both groups are below `k`, the total is below `2k`. So check the total first. When it is below `2k`, no split is great and the answer is 0. Otherwise no split has both groups short, and doubling is exact.

### Counting the short groups

Now count the ways group one can have a sum below `k`. Keep one count for each sum from 0 to `k - 1`, and take the numbers one at a time. A number stays out, and the sum is unchanged. Or it goes in, and the sum grows by that number.

The picture below uses `[2, 5, 1, 3]` with `k = 4`. Watch the 5: no short group can hold it.

<figure data-figure="counts"></figure>

This is dynamic programming, in the shape called subset sum or 0/1 knapsack.

Each row only reads the row above it, so the code keeps one row, `small`, and changes it in place.

<figure data-figure="one-row"></figure>

The order matters. Going from small sums to large, box 2 would read box 1 just after the number 1 changed it. The 1 would be used twice. On this example that mistake returns 2, not 6.

### Taking them away

Add up the last row, and the failing splits are counted.

<figure data-figure="take-away"></figure>

Subtracting a count of bad cases from the count of everything is called complement counting.

### Why it's correct

Every short group one leaves the newest number out or puts it in. Those two cases share no group and miss none, so each box adds exactly two counts. Group two is whatever group one leaves, so each short group one is exactly one split.

The check must be `total < 2k`, not `total <= 2k`. Twelve ones with `k = 6` add up to exactly `2k`, and 924 splits are great.

Take the modulo at every addition. After it, the last subtraction can go below zero, so C++, Java and JavaScript add the modulus back.

### Cost

Each of the `n` numbers visits at most `k` sums, so the time is O(n · k), at most a million steps. One row of `k` counts is O(k) space. Keep the total in 64 bits in C++ and Java: it can reach 10¹².
