## Copy the first number to the end

Measuring a gap is easy: subtract, then drop the sign. The hard part is measuring every pair. An array is a line, but the question is about a ring.

Start with the obvious walk. Compare each number with the one after it, and stop at the last. The picture below runs that on `nums = [1, 2, 3, 4, 100]`. Watch the line between 100 and 1.

<figure data-figure="missed-pair"></figure>

A ring of five numbers has five pairs of neighbours, but the walk measured only four. It returned 96. The missed pair, 100 and 1, is 99 apart.

The missed pair starts at the last number, which has nothing after it. So give it something: write the first number again at the end. The picture below measures the same ring this way.

<figure data-figure="ring-cut"></figure>

Now every pair of neighbours sits side by side in the longer row. None is missed, so the largest gap found is the answer.

This takes O(n) time, one step for each number. The longer row is a second copy of the array, so it takes O(n) extra space. That is a lot of copying to reach one number we already have.

## Compare each element with the next one

We don't need the copy. We only need the last position to know that its next position is 0.

The remainder after a division does that. For position `i`, the next position is `(i + 1) % n`, where `n` is the length. Anywhere before the end, `i + 1` is smaller than `n`, so the remainder is `i + 1` itself. At the last position, `i + 1` equals `n`, so the remainder is 0. This is a circular array, walked with the modulo operator.

The picture below runs it on the second example, `[-3, 8, -20, 5]`. Each step measures one line of the ring and fills one row of the grid. Watch the next position in the last row.

<figure data-figure="one-lap"></figure>

### Why nothing is missed

Going clockwise, each position has exactly one line to the position after it. So `n` positions own all the lines of the ring. Visiting each position once measures every pair.

With only two numbers, the one pair is measured twice, once from each side. Both gaps are the same, so the answer is still right.

### Drop the sign

A gap is a distance, so it is never negative. Without the absolute value, a pair counts in one direction only. On `[1, 5, 2]`, taking each number minus the next one gives -4, 3 and 1. That version returns 3, but the answer is 4, between 1 and 5.

### Cost

There are `n` positions and each takes constant work, so this is O(n) time. It can't be faster, because every number could be part of the largest gap. Only the two positions, the gap and the best are stored, so it is O(1) space.
