## Try every removal and every cut

There are two choices to make: which value goes, and where to cut. The first one changes the sum we are trying to halve.

The simplest way tries them all. Take one value out and add up the rest from the front. Each sum on the way is the sum of one possible first part. The cut works if that sum equals the sum of what follows.

The picture below runs this on `[4, 3, -2, 6, -4, 1]`, the fourth example. Each row of the grid is one removal. The orange cell at the end of a row is the sum of all that stays. A blue sum that is half of it is a cut that works.

<figure data-figure="every-choice"></figure>

It is correct, because no choice is skipped. But every removal adds up almost the same values again. With 100,000 values that is about 10 billion additions. It takes O(n²) time, and O(n) space for the sums.

## Running totals with first and last cut positions

Add the list up only once, with nothing taken out. The sum of everything up to a value is the running total there. Can those totals still answer a question about a list with a value missing?

They can. Say we take out `x`. The rest sums to `total - x`, so each part must sum to half of that. Now there are two cases.

- The cut comes after `x`. The running total at the cut still counts `x`, so it must be `half + x`.
- The cut comes before `x`. The running total never reached `x`, so it must be `half`.

The picture below shows one of each on a small list.

<figure data-figure="two-sides"></figure>

So one removal needs only two questions. Is there a cut after `x` with running total `half + x`? Is there a cut before `x` with running total `half`?

A hash map, which finds a stored value in constant time on average, answers both. It goes from a running total to a cut. We name a cut by how many values it has on its left.

Negative values can make the same total appear at several cuts. For a cut after `x`, keep the last one: if even that is not past `x`, none is. For a cut before `x`, keep the first, for the same reason. So we store two maps.

The picture below runs this on the same list as before. The braces show which total each side needs. Watch the grid: two lookups cross out a whole row.

<figure data-figure="two-lookups"></figure>

Running totals used this way are called prefix sums.

### Why it is correct

A cut has the removed value on one side or the other. Each side has exactly one running total that makes the parts equal, and we look for both. If `total - x` is odd, no two equal integers add up to it, so that removal is skipped.

### Two traps

**One map for both sides.** Suppose we kept only the first cut for each total. On the same list, taking out the 6 needs a later cut with total 7. The picture below shows what happens.

<figure data-figure="only-first-cut"></figure>

**An empty part.** On `[7, 1, 2, -3]`, taking out the 7 leaves values that sum to 0. A cut right after the 7 has running total 7, which is `half + x`. But nothing is left in the first part. So the map for cuts after `x` starts at 2 values, and the map for cuts before `x` stops at `n - 2`.

### Cost

One pass makes the running totals, one pass fills each map, and one pass tries each removal with two lookups. That is O(n) time on average. The totals and the maps hold up to `n` entries each, so it is O(n) space.
