## List every gap and sort them

We want one gap, but it is hidden among the gaps of every pair. The simplest way is to list them all, sort the list, and read place `k`.

The picture below does this on the third example, `[8, 1, 5, 12]` with `k = 3`. Each step fills one row of the grid.

<figure data-figure="list-every-gap"></figure>

This is correct, because every pair is in the list once. But 10,000 values make about 50 million pairs. Building and sorting that list takes O(n² log n) time and O(n²) space, all to read one number.

## Binary search the answer, count pairs by a double loop

Turn the question around. Guess a gap, `mid`, and count the pairs whose gap is at most `mid`.

- **At least `k` pairs fit.** They fill place `k`, so the answer is `mid` or lower.
- **Fewer than `k` pairs fit.** Place `k` is further along, so the answer is above `mid`.

A bigger guess can only add pairs, never lose them. So one count rules out every guess on one side. Guess the middle of what is left each time, and the range halves. This is binary search on the answer.

The picture below runs it on the same example. Each dot is the gap of one pair, so counting means counting the dots up to the line. Watch the white part shrink to one value.

<figure data-figure="halve-the-range"></figure>

The first guess, 5, is not a gap in the list at all. That is fine: the search doesn't stop at the first guess with enough pairs. It stops at the smallest one. The count reaches `k` only when a gap of exactly that size joins, so the smallest one is always a real gap.

Start `lo` at 0, not 1. Two equal values have a gap of 0. On `[5, 5, 9]` with `k = 1`, a search from 1 returns 1, but the answer is 0.

Let W be the widest gap. The search makes about log W guesses, at most 20 here, and needs O(1) space. But each count still looks at every pair, so the time is O(n² log W). At the limits that is up to a billion checks.

## Binary search the answer, count pairs with a sliding window

The search is fine. The count is what's slow, and sorting the values first fixes it.

Sorting changes no gap, because a gap is an absolute difference. But now take one value as the right end of a pair. The closer a value is to it in the list, the smaller their gap. So the partners that fit sit side by side, just before the right end. Finding the first one, `left`, is enough: there are `right - left` of them.

When the right end moves on, its value never gets smaller. A value that was too far away stays too far away. So `left` only moves forward, and together the two ends form a sliding window.

The picture below runs the whole search on the fourth example, `[22, 20, 23, 21, 20]` with `k = 7`. It takes two guesses, one pass over the columns for each. Watch the left end: one look at each column is enough to count all of it.

<figure data-figure="count-with-window"></figure>

### Why the count is right

Every value from `left` up to the right end is within `mid`, so all of them count. Every value before `left` was more than `mid` below this right end or an earlier one, so none of them count. No pair is counted twice, because each pair has one right end.

Move `left` only when the gap is over `mid`. If it also moves when they are equal, pairs with a gap of exactly `mid` are lost. On the third example that mistake returns 5, not 4.

### Cost

In one count, the right end moves n times and `left` moves at most n times. So each guess costs O(n), not O(n²). There are about log W guesses, and sorting comes first, so the time is O(n log n + n log W). The sorted copy takes O(n) space, and the search itself keeps only a few numbers.
