## Measure every range

We want an AND as near the target as possible, but it can land above the target or below it. We can't tell from the numbers which range comes nearest.

The simplest way is to measure every range. Pick the position where the range ends. Then start it one place earlier at a time, and keep its AND in `value`. Taking in one more number costs one operation: `value &= arr[start]`. Compare each distance from the target with the best so far.

The picture below does this for `[5, 14, 12, 11]` with target 7. The grid has a cell for every range. Watch each column fill from the bottom up.

<figure data-figure="every-range"></figure>

No range is skipped, so the answer is right. But `n` numbers have `n × (n + 1) / 2` ranges. For 100,000 numbers that is about 5 billion. The time is O(n²), which is too slow. The space is O(1).

## Keep the AND values of ranges ending here

Look at the last column of that grid: all the ranges that end at the 11. From the bottom up, the ANDs are 11, 8, 8 and 0. The picture below lists them in that order from the top down, in binary.

<figure data-figure="last-column"></figure>

**Making a range longer never turns a bit back on.** So its AND either stays the same or loses at least one bit. Numbers up to 1,000,000 have at most 20 bits, so the AND can change at most 20 times. However many ranges end at a position, they give at most 21 different values.

Now we need those few values without looking at every range. They come from the position before. A range that ends at the current number `x` is one of two things:

- a range that ended one position earlier, with `x` added, so its AND is the old value AND `x`
- `x` alone

So keep one small set, `ending_here`. For each `x`, AND it into every value of the set, add `x`, and drop the repeats. Then measure what is left against the target.

The picture below runs this on the same list. The blue number is `x`, and the arrows show what it turns each kept value into. Watch the 12 arrive: one value turns up twice, and one copy goes.

<figure data-figure="carry-values"></figure>

### Why nothing is missed

Every range ends somewhere, and its AND is in `ending_here` when we reach that position. Dropping a repeat is safe. Two ranges with the same AND, both ending here, will still match after any later number is added to both.

Don't forget `x` alone. On `[12, 5, 3]` with target 12, the single 12 is a perfect hit, so the answer is 0. If only ranges of two or more numbers are measured, the result is 8.

Measure at every position, too, not only at the end. On `[15, 7, 6, 5, 3]` with target 10, the nearest value is the 7, which is 3 away. The ranges that end at the last number get no nearer than 7 away.

### Cost

Let M be the largest number, so it has about log M bits. Each of the `n` numbers is ANDed into at most 21 values, so the time is O(n log M). For 100,000 numbers that is about 2 million ANDs at most, not 5 billion ranges. Only the values for one position are kept, so the space is O(log M).
