## Check the sums in order

We can't see `C`, only its running sums. So we need to read from a sum whether the 0 has been counted yet.

Suppose `C` held only 1s. Positions start at 0, so the sum at index `i` covers `i + 1` entries and would be `i + 1`. The single 0 makes every sum from its position on one smaller, which is exactly `i`.

So comparing a sum with its index tells us which side of the 0 we are on. The picture below looks at two sums of the third example, with the hidden array drawn above them.

<figure data-figure="one-short"></figure>

A sum equal to its index means the 0 is there or earlier. The first such sum is on the 0 itself. The simplest way to find it is to walk from the left and stop at the first match.

<figure data-figure="in-order"></figure>

This is correct, but each green sum rules out only one position. With 100,000 entries and the 0 at the end, it takes 100,000 checks. That is O(n) time. It stores only the position and its sum, so space is O(1).

## Binary search for the switch

The scan uses less than each sum tells us. A sum that is one more than its index says every entry up to there is 1. A sum equal to its index says the 0 isn't after it. Either way, one look settles a whole side.

So keep a range, `lo` to `hi`, that always holds the 0. Look at the middle position, `mid`, rounded down:

- If `prefix_sums[mid]` is one more than `mid`, the 0 comes later. Move `lo` to `mid + 1`.
- If `prefix_sums[mid]` equals `mid`, the 0 is at `mid` or earlier. Move `hi` to `mid`.

Repeat until `lo` and `hi` meet. This is binary search, used to find where a yes-or-no answer changes. Step through the third example below, and watch what each look crosses out.

<figure data-figure="halve"></figure>

Three checks are enough here, where checking in order took five.

### Why the last position left is the answer

A position is crossed out only when it can't hold the 0. `C` always has a 0, so it is still in the range. When one position is left, that is the answer.

It needs no final check, even if nobody looked at it. The picture below runs the fourth example, where the 0 is at the very end.

<figure data-figure="never-checked"></figure>

The loop always ends. The middle is rounded down, so `mid` is below `hi` while two or more positions are left. Moving `hi` to `mid` therefore makes the range smaller every time.

### Three traps

**Dropping a middle that matches.** Many binary searches move `hi` to `mid - 1`. Here the middle may be the 0 itself. The picture below makes that mistake on the first example.

<figure data-figure="dropped-middle"></figure>

**Stopping at any match.** With `[1, 2, 2, 3, 4, 5, 6, 7]`, the first middle is index 3, and it holds 3. That is a match, but the 0 is at index 2.

**Looking for a repeated sum.** The sum stays the same at the 0, so two neighbours are equal. But a 0 at index 0 has no neighbour before it. With `[0, 1]` nothing repeats, and that scan finds no answer.

### Cost

Each check leaves at most half of the range, rounded up. For 100,000 entries, one position is left after at most 17 checks. That is O(log n) time. We store only `lo`, `hi`, `mid` and one sum, so space is O(1).
