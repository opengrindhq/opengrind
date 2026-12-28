## Try every pair

A pair that adds up to exactly `x` may not exist. So we can't look for one sum and stop. Any pair might be the closest.

The simplest way is to add every pair. For each sum, work out its gap: how far it is from `x`, on either side. Keep the pair with the smallest gap.

The picture below does this for the fourth example, `arr = [1, 2, 7, 9, 16]` with `x = 13`. The grid has a cell for every pair: its row is the earlier value, its column the later one. The number line shows each sum beside `x`.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 values make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

Look at the full grid again. The list is sorted, so the sums grow along every row and down every column. The brute force never uses that.

## Walk in from both ends

Add the smallest value and the largest one: 1 + 16 = 17, which is above 13.

Now keep the 16 and try any other partner. Every other partner is at least 1, so the sum is at least 17. It is no closer to 13. One sum has settled every pair that 16 is in, so 16 can go.

The other side works the same way. When a sum is below `x`, the left value already has the largest partner in play. Any other partner gives a sum no higher, so no closer. The left value can go.

So keep one position at each end of the list:

1. Add the two values and work out the gap. If it is smaller than the best gap, keep this pair.
2. If the sum is below `x`, move left in. If it is above, move right in.
3. Stop when the two positions meet, or when the sum is exactly `x`.

In the picture below, watch the number line. Orange is the gap we just measured. Grey is where every other pair with the dropped value lands: always on the far side.

<figure data-figure="walk-in"></figure>

Moving two positions toward each other like this is called two pointers. The brute force added ten pairs here; this added four.

### Why nothing is missed

A value is dropped only after its closest pair among the values in play is measured. That pair was compared with the best before the move. So the best can lose a value from the list, as it loses 2 here, and still hold the right pair.

The best pair is not always the last one added. In the picture it is the third of four. Gaps can grow and then shrink again, so don't stop when a gap gets worse.

### Both sides count

The closest sum may be below `x` or above it. The picture below makes the same moves, but keeps a pair only when its sum reaches `x`.

<figure data-figure="below-ignored"></figure>

On `arr = [1, 2, 4, 8]` with `x = 13` it is worse still. Every sum is below 13, so this version keeps no pair at all.

### A sum that lands on x

A gap of 0 can't be beaten, so the loop stops there. The picture below shows that on the second example, where the answer is two equal values.

<figure data-figure="exact-hit"></figure>

Equal values need no special case. The loop runs only while left is before right, so the two positions always differ.

### Cost

Each sum drops one value or ends the loop, so there are at most `n - 1` sums. Each takes constant work, so this is O(n) time. Only two positions, the best pair and its gap are stored, so it is O(1) space.
