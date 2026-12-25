## Try every split

You can't place one element well on its own. Whether it belongs in the first group depends on where all the others go.

The simplest way is to try every split. Each element is in the group or not, and the other group gets the rest. Add up both groups and keep the smallest gap.

The picture below does this for `[1, 1, 4]`, one split in each row. Watch the first three rows. Two of them hold different elements but have the same sums.

<figure data-figure="every-split"></figure>

No split is skipped, so the answer is right. But every new element doubles the number of splits. With `n` elements there are 2ⁿ splits, and adding up a group takes up to `n` steps. That is O(2ⁿ · n) time, far too slow for 100 elements. The space is O(n): one bit for each element, to say which group it is in.

## Track reachable totals

Many different groups have the same sum, and the gap depends only on the sum. So keep the sums, not the groups. The total is at most 100 × 100 = 10,000, so there are few sums to keep.

Take the elements one at a time. A new element can stay out of the group, so every sum we had is still there. Or it can go in, so every sum we had also appears with the element added.

The picture below does this for the same list. Watch the second 1. One of the orange sums above it moves onto a sum that is already marked.

<figure data-figure="sums"></figure>

### Read the answer

The last row holds every sum a group can have. If one group adds up to `s`, the other adds up to `total - s`. The gap is the difference, `total - 2 × s`, when `s` is the smaller sum.

So we want the smaller sum as large as it can be. It is never above half the total. The picture below looks for the last mark up to there.

<figure data-figure="closest"></figure>

This is dynamic programming, and this shape of it is called subset sum, or 0/1 knapsack: each element is used once or not at all.

An even total doesn't promise a gap of 0. Here the total is 6, but no group adds up to 3, so the answer is 2.

### One row is enough

Each row only reads the row above it. So we can keep one row, `can`, and update it in place. Sum `s` gets a mark when `s - x` has one.

Now the order matters. The picture below uses `[1, 4]` and visits the sums from the total down.

<figure data-figure="downward"></figure>

Each step reads a smaller sum, which this element hasn't touched yet. Going from small to large breaks that. The next picture runs it on the same list.

<figure data-figure="upward"></figure>

The single 1 is counted again and again. The code returns 1, but the answer is 3.

### Why not put each element in the lighter group?

Going from largest to smallest, that sounds fair, but it can miss. On `[3, 3, 2, 2, 2]` it puts the two 3s in different groups. It ends with 7 and 5, a gap of 2. But 3 + 3 and 2 + 2 + 2 are both 6, so the best gap is 0.

### Cost

Let T be the total. Each of the `n` elements visits at most T + 1 sums, so the time is O(n · T). That is about a million steps at most. One row of T + 1 marks is O(T) space.
