## Try every subset

Each value is either chosen or left out, and no single value tells us whether the final sum will be in range. A sum that is too high may come back down with a negative value.

The simplest way is to add up every subset and count the sums from `low` to `high`. A number from 0 to 2^n - 1 can stand for a subset: bit `i` says whether `values[i]` is chosen. The picture below does this on the first example. Each row is one subset.

<figure data-figure="every-subset"></figure>

It is correct, because no subset is skipped. But each extra value doubles the rows. For 30 values that is 2^30, over a billion subsets, and each takes up to 30 additions. That is O(2^n × n) time and O(1) space, which is too slow.

## Two halves with sorted sums and binary search

Whatever you choose, part of it comes from the left half of the list and the rest from the right half. So its sum is one left sum plus one right sum. The picture below cuts the fourth example in two and lays out every subset.

<figure data-figure="two-parts"></figure>

The grid holds every subset, but its sides are short. For 30 values, each half has 15, so each side has 2^15 = 32,768 sums. Those are easy to list. The billion cells between them are the part to avoid.

### List the sums of each half

Start each half with one sum, 0, for choosing nothing. Then take its values one at a time. Keep every sum you have, and add a copy of each with the new value in it.

<figure data-figure="half-sums"></figure>

### Count the partners of each left sum

Take one left sum, `s`. Its partner must bring the total to at least `low` and at most `high`. So the partner must be from `low - s` to `high - s`.

Sort the right sums. Now the partners that fit sit side by side, in one block. We only need the two ends of that block, not each partner in it. Watch the green block: its length is the count for that row.

<figure data-figure="partners"></figure>

A binary search finds each end by halving the list again and again. One search finds `first`, the first right sum that is at least `low - s`. The other finds `past`, the first right sum above `high - s`. The block holds `past - first` sums. When nothing fits, both searches stop at the same place and the count is 0.

Splitting the problem in two and joining the halves like this is called **meet in the middle**.

### Why the count is right

Every subset has exactly one left part and one right part, so it is exactly one cell of the grid. Each row counts just the cells whose total is in range. So no subset is missed, and none is counted twice.

Equal sums must all stay in the lists, because they come from different subsets. The test `four-equal` has four 1s and asks for a sum of 2. The answer is 6, but dropping repeated sums gives 3.

Both ends of the range count too. Stopping just before `high - s` loses every total that is exactly `high`. The test `exact-high-trap` catches it:

<figure data-figure="strict-high"></figure>

### Cost

With `n` values, each half has about 2^(n/2) sums. Sorting one such list takes O(2^(n/2) × n) time. Each left sum needs two searches of about `n/2` steps, which adds up to the same. For 30 values, the searches take about a million steps in all.

Both lists are stored, so the space is O(2^(n/2)). That is the price of the speed: trying every subset needs almost no memory.
