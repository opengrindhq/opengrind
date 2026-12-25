## Compare every pair

A gap is easy to work out: the larger value minus the smaller. But the list comes in no useful order, so the closest two values may sit anywhere in it. We don't know which pairs to measure.

The simplest way is to measure them all. Keep the smallest gap seen. Then go over the pairs again, collect each one with that gap, smaller value first, and sort what you collected.

The picture below runs the first part on the fourth example, `[9, 16, 1, 13, 6]`. Watch the green cells: they hold the smallest gap so far.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 values make about 5 billion pairs. That is O(n²) time, which is too slow. The answer takes O(n) space, because at most `n - 1` pairs can tie.

## Sort, then compare neighbours

Most of those gaps were never worth measuring. Take 6 and 13. The picture below shows what happens when another value lies between two values.

<figure data-figure="value-between"></figure>

The value in the middle splits the gap into two smaller ones. So the closest pair never has a value between its two members. In other words, its members are neighbours in order of size.

Sorting puts those neighbours side by side. A list of `n` values has only `n - 1` neighbouring pairs, so one walk measures them all.

In the picture below, each step measures one value with the next. Then it crosses out every wider pair in that value's row. Brute force filled all ten cells; here four are enough.

<figure data-figure="smallest-gap"></figure>

Now we know the smallest gap, but several pairs may have it. So walk the neighbours a second time and keep each pair whose gap matches.

<figure data-figure="collect"></figure>

The values are sorted, so each pair already has its smaller value first. The pairs come out in ascending order too, with no second sort.

### Why nothing is missed

Every pair is either neighbours, and measured, or has a value between its members. In the second case some neighbouring gap is strictly smaller, because no two values are equal. So such a pair can't win, and it can't tie either.

The sort is what makes this true. On `[10, 1, 11, 2]`, comparing neighbours in the order given returns `[[1, 10], [2, 11]]`. The closest values, 1 and 2, are never compared.

Ties are the other trap. On `[1, 2, 4, 5]`, stopping at the first closest pair returns only `[[1, 2]]`, but 4 and 5 are just as close.

### Cost

Sorting takes O(n log n) time. The two walks take O(n) each, so the sort decides the total: O(n log n). The sorted copy and the answer take O(n) space.
