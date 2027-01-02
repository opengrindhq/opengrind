## Try every window

We want the largest array, but sorting a block puts its small numbers first. So it isn't clear which block to pick.

There are only `n - window + 1` blocks. The simplest way is to try them all. Sort each block in a fresh copy of the array, compare the copy with the best so far, and keep the larger one.

The picture below walks the fourth example. Watch the coloured position, where the two arrays first differ. That one position decides which array is larger.

<figure data-figure="every-block"></figure>

It is correct, because no block is skipped. Each block costs a copy, a sort and a comparison. That makes O(n² log n) time in the worst case, and O(n) space for the copies. With at most 2,000 numbers it is fast enough.

But we build each result in full, when one position decides the winner. Can we find that position without building anything?

## Keep the longest front unchanged

Take one block and read it from the left. A number stays where it is as long as nothing smaller comes after it in the block. At the first number that does have something smaller after it, sorting puts that smaller number in its place. Call this position the block's drop.

So sorting never makes the array larger. Either the block is already in order and nothing changes, or the first change is a drop. We can't gain anything. We can only push the drop as far right as possible.

The picture below finds the drop of each block in the fourth example. Green numbers stay as they were, and the red one is the drop. Watch for the longest green run.

<figure data-figure="longest-front"></figure>

To find a block's drop, scan the block from right to left and remember the smallest number seen. Each time a number is larger than that, it becomes the drop. The last one recorded is the leftmost. Only the winning block is ever sorted.

### When the block is already in order

A block in order has no drop. The code gives it the value `n`, one past the last position, so it beats every real drop. The picture below shows this on the first example.

<figure data-figure="already-in-order"></figure>

### Why the earlier block wins a tie

Say one block drops at position 2 and another at position 5. At position 2 the second result still holds the original number, and the first holds a smaller one. So the later drop wins.

Now say two blocks drop at the same position. Both leave everything before it alone, and both sort from there on. The later block only sorts further right. Sorting further can't make the array larger, so the earlier block is at least as good.

Taking the later block instead breaks on the fourth example. It returns `[3, 7, 5, 1, 2, 4, 6]`, but `[3, 7, 5, 1, 2, 6, 4]` is larger.

### Cost

Each of the `n - window + 1` blocks is scanned once, `window` numbers at a time. That is O(n × window) time, and at most about a million steps here. The one sort at the end fits within that bound. The result takes O(n) space, and the scan itself keeps only a few numbers.
