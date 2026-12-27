## Check every earlier value

A value may fit after many earlier ones, and we can't tell which choice leads to the longest subsequence. So we work out one number for each value: the longest valid subsequence that ends there.

Say the new value is `v`. It can follow an earlier value that is smaller, by at most `k`. Among those, take the one with the longest subsequence and add 1. If there is none, `v` starts alone with length 1.

The picture below walks the first example, one value at a time. Watch the green boxes: they sit under the values `v` can follow.

<figure data-figure="scan-back"></figure>

It is correct, because every valid subsequence that ends at `v` is either `v` alone or has some earlier value just before it. We try them all.

But 100,000 values mean about 5 billion checks. That is O(n²) time and O(n) space, which is too slow.

## Segment tree over the values

The values that `v` can follow are scattered through the list. But as numbers they are together: every one lies from `v - k` up to `v - 1`.

So keep the lengths by value, not by position. The picture below runs the third example this way. Watch the blue boxes: they are always one unbroken stretch.

<figure data-figure="by-value"></figure>

If a value comes again, it shares the box. Its new length is never smaller than the old one, because everything it could follow before is still there. So one length for each value is enough.

Two jobs are left for each `v`: find the largest length in a stretch, and store one length. Reading the stretch box by box is still slow, because `k` can be 100,000.

### Read a range

Put a circle over every two boxes, then over every two circles, up to a single one. Each circle holds the larger of the two under it. This is a segment tree, a tree where each node sums up one range.

The picture below takes the last step again: 7 has arrived, and it can follow 3 to 6. It shows the corner of the tree over the values 0 to 7. Watch how the range is covered from its two ends.

<figure data-figure="read-range"></figure>

In the code, `lo` and `hi` are places in the list that holds the tree. The node at place `p` has its parent at `p // 2`. An odd place is a right-hand child. So an odd `lo` is read alone, and an odd `hi` means the node just before it is read alone.

### Store a length

A new length can change only the nodes straight above its box. The picture below stores the 3 for 7, then a smaller length.

<figure data-figure="store-length"></figure>

The climb must keep the larger number. Take `nums = [2, 3, 2, 6, 4]` with `k = 2`. The second 2 has length 1. Written over the node for 2 and 3, it hides the 2 stored for 3. The answer comes out as 2, not 3.

### Why it's correct

The range read holds exactly the values `v` can follow. The nodes read cover each of them once and nothing else, so `found` is the best length to extend. The range stops at `v - 1`: if it included `v`, then `[5, 5, 5]` would give 3, not 1.

The shortcut for the ordinary problem doesn't work here. It keeps only the smallest end for each length, since a smaller end leaves more room. With a limit on the step, a smaller end can be too far below. On `nums = [5, 1, 8]` with `k = 3`, keeping 1 in place of 5 loses 5, 8.

### Cost

The tree has 131,072 boxes, the first power of two that covers 100,000. So it is 17 levels deep. A range takes at most two reads on a level, and a store at most one write.

That is O(n log V) time and O(V) space, where V is the largest value allowed. For 100,000 values it is a few million steps, not 5 billion.
