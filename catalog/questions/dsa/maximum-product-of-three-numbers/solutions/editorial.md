## Try every triple

Large values make large products, until the signs get in the way. Two negatives multiply to a positive, so two values far below zero can beat two large ones.

The simplest way ignores all that. Multiply every choice of three positions and keep the largest product. The picture below does this on the first example. Watch the signs: two negatives give the best product, and one negative drags it below zero.

<figure data-figure="every-triple"></figure>

It is correct, because no choice is skipped. But 10,000 values make about 167 billion choices. That is O(n³) time and O(1) space, which is far too slow. Most of those choices never had a chance.

## Sort, then compare two candidates

Only two choices can win, and both sit at the ends of the ordered list.

A product above zero has either no negatives or exactly two:

- **No negatives.** Larger values always help, so take the three largest.
- **Two negatives.** The two furthest below zero have the largest product. Multiply it by the largest value.

So sort the values and work out both products. The picture below does it on seven values. Watch the ends: a bracket marks each group, and the values in neither are crossed out.

<figure data-figure="two-ends"></figure>

### When nothing is positive

Sometimes no choice gives a product above zero. The three largest still win:

- If the list has a zero, it is among the three largest, so they give 0.
- If every value is negative, we want the product closest to zero. The three largest values are the closest to zero.
- Otherwise the list is just two positives and one negative. There is only one choice.

The picture below works out both products on a list of negatives.

<figure data-figure="all-below-zero"></figure>

### The near-misses

Each product alone fails. On `[-1000, -1000, 1, 2]` the three largest give -2,000, but the answer is 2,000,000. On `[2, 5, 6, 9]` the two smallest with the largest give 90, but the answer is 270.

### Cost

Sorting takes O(n log n) time. The code sorts a copy, so the space is O(n).

## Track the extremes in one pass

Sorting puts every value in order, but we read only five: the three largest and the two smallest. We can find those by reading the list once.

Keep three slots for the largest values so far and two for the smallest. Each new value is compared with both groups. When it enters a slot, the values after it move down one and the last falls out.

A value that falls out never comes back. For the largest group, three values at least as large are already held, and those slots only ever rise. The smallest group works the same way, downwards.

The picture below reads the same seven values. Watch the grey band between the two groups. It only grows, and any value inside it is out for good.

<figure data-figure="hold-five"></figure>

At the end, the two products are the same as before: the three largest, or the two smallest with the largest.

The order of the moves matters. When a new largest value arrives, the old first and second must each move down before the new value is written. Otherwise one of them is lost.

### Cost

Each value takes at most five comparisons, so this is O(n) time. Five slots are kept however long the list is, so it is O(1) space.
