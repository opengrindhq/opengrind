## Try every group

One group's power is easy to find. The trouble is how many groups there are.

Start with one group. Put its values in order. Two values that aren't neighbours are at least as far apart as the neighbours between them. So the smallest gap between neighbours is the power.

Order matters here. In `nums = [1, 10, 2]` with `k = 3`, the gaps as picked are 9 and 8. But 1 and 2 are only 1 apart, so the power is 1.

The picture below measures every group of an example. Each group gets a column with one box for each unit of its power. Watch the columns fill: the number of filled boxes is the answer.

<figure data-figure="one-by-one"></figure>

This is correct, because every group is measured. But 50 values make about 126 trillion groups of 25. With `C(n, k)` groups, it takes O(C(n, k) · k log k) time and O(k) space. We need the total without visiting each group.

## Count groups for each candidate power

We need the number of filled boxes, not the height of each column. So count the same boxes in layers, from the bottom up.

Box number `t` of a column is filled exactly when that group's power is at least `t`. So the width of a layer is a count: how many groups have every two values at least `t` apart?

A power is always the gap between two of the numbers. So the width can change only at those gaps, and we stop only there. If the last stop was `prev_gap`, the layer is `t - prev_gap` high. Multiply that by the count.

The picture below fills the same boxes, one layer at a time.

<figure data-figure="layers"></figure>

### Counting the groups for one gap

Now we need the count without listing groups. Sort the numbers, and build each group from its smallest value to its largest.

To add a value, we check only the last one in the group. If the new value is at least `t` above the last, it is further still above the earlier ones. So groups that end at the same value can share one count.

A value `a[j]` can follow anything up to `a[j] - t`. Add up the counts of the shorter groups that end there, and we have the groups that end at `a[j]`. Building bigger counts from saved smaller ones is called dynamic programming.

In the picture below, watch the blue boxes: they are what the largest number adds up.

<figure data-figure="chains"></figure>

The blue boxes always start at the left. So we keep running totals of that row, called prefix sums. Then each sum is a single read, at the last position that is low enough. The code finds that position, `lim[j]`, by binary search.

### Why the total is right

Take any group with power `p`. It is counted at every stop up to `p`, and at none after. The heights of those layers add up to exactly `p`. So each group adds its own power, once.

Equal values stay as separate entries, so groups are still counted by position. A group with two equal values has power 0. It is never counted, because every stop is above 0.

A near-miss is to multiply the count by `t` itself, not by the step up from the last stop. That fills the lower boxes again at each stop. On `nums = [6, 11, 1, 3]` with `k = 3` it returns 19, not 12.

### Cost

There are at most `n(n - 1) / 2` gaps, which is 1,225 for 50 values. For each gap, `n` binary searches find the limits, then `k - 1` rounds go over the `n` values. That is O(n³ · (k + log n)) time, so at most O(n⁴), or about 3 million small steps here.

The list of gaps takes O(n²) space. The counts take O(n) more.

The counts grow fast, so they are taken modulo `10^9 + 7`. The method only adds and multiplies them, so reducing early never changes the result.
