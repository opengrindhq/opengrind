## Check every pair

A value in `arr1` is clear only when every entry of `arr2` is far enough away. The entries come in no order, so we don't know which one might be too near.

The simplest way is to measure them all. For each value, take its gap to one entry after another. A gap of `d` or less settles it: the value is not clear, and we can stop there. If every gap passes, count it.

The picture below runs this on the first example. Each row is a value of `arr1`, and each step measures one gap.

<figure data-figure="every-pair"></figure>

This is correct, because no entry is skipped until the value is settled. The cost is one gap for every pair, at worst. With `n` values and `m` entries that is O(n·m) time and O(1) space.

Here that means at most 500 × 500 = 250,000 gaps, which is fast. So this version is a fine answer at these sizes. It is only slow when the arrays grow.

## Check the entry on each side

For one value, only its nearest entry matters. If the nearest is more than `d` away, every other entry is too.

So put a copy of `arr2` in order. Now a value `x` falls somewhere among the entries. One entry is the first at or above `x`, and one is just below it. Every other entry is behind one of those two, so it is no nearer. Two gaps settle each value.

The picture below settles four values against two entries. Watch which entry is crossed out, and why it can be skipped.

<figure data-figure="each-side"></figure>

A value below every entry, or above them all, has an entry on one side only. A missing entry can't be too near, so the code skips that side.

### Finding the place

We still need the first entry at or above `x`, without walking past every entry. Compare `x` with the middle entry.

- If that entry is below `x`, the one we want comes later. Drop it and everything before it.
- If not, it may be the one we want. Drop only what comes after it.

Each look drops about half of what is left. This is binary search. For 500 entries it takes at most 9 looks.

### Why it's correct

The two entries we measure include the nearest one. If both gaps are more than `d`, every gap is, so the value is clear. If either is not, that entry alone rules the value out.

### Two traps

**Looking at one side only.** The nearest entry can be the one below. The picture below runs a version that looks only above, on the same values. It returns 4, but the answer is 2.

<figure data-figure="one-side"></figure>

**Accepting a gap of exactly `d`.** The gap must be more than `d`. On `distance-exactly-d`, the only gap is 3 and `d` is 3, so the answer is 0.

### Cost

Ordering the copy takes O(m log m) time. Each of the `n` values then takes O(log m) to place, plus two gaps at most. The total is O((n + m) log m) time. The copy takes O(m) space.
