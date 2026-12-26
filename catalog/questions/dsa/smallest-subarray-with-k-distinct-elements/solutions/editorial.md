## Try every start

What's hard here: you can see when a part has enough different values, but not whether a shorter one is hiding nearby.

So try every start. Walk right, adding values to a set, until the set holds `k` different ones. Stop there, because going further only makes the part longer. Keep the shortest part found. Replace it only when a new one is strictly shorter, so the earlier start wins a tie.

The picture below runs this on `values = [4, 1, 1, 2, 3]` with `k = 3`. The grid has a cell for every part: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

It is correct, because every start gets its shortest part. But each walk forgets what the last one read, and reads most of it again. With 200,000 values that can be about 20 billion reads. That is O(n²) time. The set can hold every value, so it takes O(n) space.

## Trim one part with counts

The insight: when a part works, don't throw it away. Trim its left end for as long as it still works, then carry on to the right.

To know what can go, keep `counts`, a map from each value in the part to how many copies the part holds. The number of entries is the number of different values. For each new value on the right:

1. Add it to `counts`.
2. While there are more than `k` entries, drop the left value. Remove its entry when its count reaches 0.
3. If there are exactly `k` entries, look at the left value. While its count is above 1 it is spare, so drop that copy.
4. The part can't be trimmed further. Keep it if it is strictly shorter than the best.

In the picture below, each step settles one column of the grid. Watch the last step. The 4 goes because there are too many different values. Then a 1 goes because it is spare.

<figure data-figure="trim"></figure>

This technique is called a sliding window.

### Why nothing is missed

A start is dropped for one of two reasons. It may have too many different values, and a later end never removes one. Or the part still works without it. Then a shorter part has been found, and a later end only makes this start's part longer. Either way that start is finished, so `left` never moves back.

A start after `left` loses a value the part needs, so it has too few. That leaves one part to measure for each end.

### The traps

Don't return the first part that works. The picture below does that on `[1, 1, 2, 1, 3]` with `k = 2`.

<figure data-figure="first-fit"></figure>

Don't replace the best on a tie. The picture below runs the correct code on a list with four equally short parts. Comparing with "shorter or equal" there returns `[4, 5]`. The answer is `[0, 1]`.

<figure data-figure="ties"></figure>

Keep trimming while the left value is spare. On `[1, 1, 1, 9, 8, 1, 1, 1]` with `k = 2`, dropping only one spare copy each time returns `[3, 4]`. The answer is `[2, 3]`.

If the counts never reach `k` entries, nothing is measured, and the answer is `[-1, -1]`.

### Cost

There are loops inside the loop, but `left` only moves forward. Each value joins the part once and leaves at most once, so the time is O(n). The map has at most one entry for each value in the list, so the space is O(n).
