## Measure every pair

An array of `n` values can be split in about `2^n` ways. Trying them all is hopeless beyond a few dozen values.

But look at what a split is worth. Only two values count: the largest of `nums1` and the smallest of `nums2`. So the value of a split is always the gap between two values of the array. No split can beat the smallest gap between any two of them.

Can a split always reach that smallest gap? The picture below builds one on the fourth example, `[13, 1, 18, 10, 6]`.

<figure data-figure="closest-pair-split"></figure>

It can, because nothing lies strictly between the two closest values. Every other value has a side where it doesn't change the largest of `nums1` or the smallest of `nums2`.

So the question becomes: how far apart are the two closest values? The simplest way is to measure every pair and keep the smallest gap. In the picture below, watch the green cell, which holds the best so far.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 values make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Sort, then measure neighbours

Most of those pairs were never worth measuring. The pair 1 and 13 has 6 and 10 between its two values, so closer pairs exist inside it.

The two closest values have nothing strictly between them. Once the values are sorted, a closest pair stands side by side. A sorted list has only `n - 1` pairs of neighbours, so one walk measures them all.

Each pair of neighbours is also a place to cut. Everything left of the cut is `nums1`, and everything right of it is `nums2`. The largest of `nums1` and the smallest of `nums2` are then the two values at the cut.

In the picture below, each step moves the cut one place. It measures the gap there, then crosses out the wider pairs in that row. Brute force filled all ten cells; here four are enough.

<figure data-figure="neighbour-gaps"></figure>

### Why nothing is missed

Take any two values that aren't neighbours after sorting. The value just after the smaller one lies between them, so its gap to the smaller one is no wider. That gap is measured, so skipping the other pair loses nothing.

Equal values need no special case. They end up side by side, and their gap is 0. On `[2, 9, 9, 15]` one 9 goes to each side.

The sort is what makes this true. On `[1, 100, 2]`, neighbours in the order given are 99 and 98 apart, so the walk would return 98. The closest values, 1 and 2, are never compared. The answer is 1.

### Cost

Sorting takes O(n log n) time and the walk takes O(n), so the sort decides the total: O(n log n). The code sorts a copy and leaves the input alone, which takes O(n) space.
