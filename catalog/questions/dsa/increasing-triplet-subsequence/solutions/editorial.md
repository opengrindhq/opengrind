## Try every triple

A rising pair is easy to spot. The hard part is knowing which pair to remember while you wait for a third value.

The plain way remembers nothing and tries every three positions, in order. It returns true when a set of three rises. No set is skipped, so it is correct. But 500,000 values have about 2 × 10^16 sets of three. That is O(n³) time and O(1) space, far too slow.

## Scan each middle value

Every rising three has a middle value. It needs something smaller before it and something larger after it. Those two checks don't depend on each other.

So take each value as the middle, and scan both sides. The picture below does this on `[5, 8, 3, 6, 1, 7]`. Watch the line at the middle value's height. A column before it must sit below the line, and a column after it must rise above it.

<figure data-figure="middle-value"></figure>

Each middle value can cost a scan of the whole list. That is O(n²) time and O(1) space. For 500,000 values it is still up to 250 billion looks.

## Smallest before, largest after

Which smaller value comes first doesn't matter, only that there is one. If any value before the middle is smaller, the smallest one is. In the same way, the largest value after the middle settles the right side.

So each middle value needs two numbers, and we can work them out as we walk. The first pass stores the smallest value before each position. The second pass walks back from the right, keeping the largest value after it, and tests each middle value.

<figure data-figure="both-sides"></figure>

Each position is visited at most twice, so this is O(n) time. The stored row takes O(n) space.

## Two markers, one pass

Can we drop the row, and never look ahead? Read from the left and think about the rising pairs seen so far. Each one waits for a larger third value. The picture below compares two of them.

<figure data-figure="lower-pair"></figure>

The pair with the lower top wins whenever the other one would. So we keep one number for all the pairs: the lowest top, called `second`. To spot new pairs we keep the smallest value read, called `first`.

Each new value then does one of three things:

- At or below `first`, it becomes the new `first`.
- Above `first` and at or below `second`, it becomes the new `second`.
- Above `second`, it finishes a rising three, and we return true.

Watch the two lines in the picture below. They only ever drop or stay, and a lower line is easier to beat.

<figure data-figure="two-lines"></figure>

This is a greedy method: it always keeps the easiest pair to finish.

### Why it is correct

`second` is only ever set to a value that had something smaller before it. That fact is about the past, so a later drop of `first` can't undo it. In the last step above, `first` is 1, but the three that rises is 3, 6, 7.

Nothing is missed either. Take any rising three. Once its middle value has been read, `second` is at or below that value. So its third value is above `second`, and we return true there or earlier.

Equal values must not count. With `x < first` in place of `x <= first`, the second 2 of `[2, 2, 3, 3]` becomes `second`. Then 3 beats it and the code wrongly returns true. The picture below walks the second example, where values repeat.

<figure data-figure="only-ties"></figure>

### Cost

Each value takes at most two comparisons, so this is O(n) time. Only two numbers are kept, so it is O(1) space.
