## Count each value

Every value has a partner except one, and nothing in a value itself says which kind it is.

The simplest way is to count. Take each value in turn and compare it with the whole list. The value counted once is the answer.

The picture below runs this on the first example.

<figure data-figure="count"></figure>

It is correct, because no value is skipped. But every count reads the whole list again, so it takes O(n²) time and O(1) space. It also ignores that the list is sorted.

## Walk the pairs

In a sorted list, equal values stand side by side. So a value's partner is always one of its two neighbours.

Take the cells two at a time from the left: positions 0 and 1, then 2 and 3, and so on. While the two are equal, they are a pair, and we move on. The first time they differ, the left one is the single value. Everything before it is already paired off, and the value after it is not its equal. The picture below walks the first example.

<figure data-figure="scan"></figure>

If every pair matches, the walk runs out of pairs and one cell is left. The last value is the answer, as in the second example.

This takes O(n) time and O(1) space. The question asks for O(log n), so one look must rule out about half the list, not one pair.

## Binary search over the pairs

Look at where the pairs start. Before the single value there are only whole pairs, so they start at positions 0, 2, 4 and so on: even positions. The single value takes up one cell. That moves every pair after it along by one, so those start at odd positions. The picture below shows this on the fourth example.

<figure data-figure="pair-starts"></figure>

So take any even position and compare its value with the next one:

- **They are equal.** A pair starts at an even position, so we are still before the single value. It lies after this pair.
- **They differ.** No pair starts here, so the single value is at this position or before it.

Going along the even positions, the two are equal up to the single value and differ from it on. The answer changes only once, so we can halve the range each time. That is binary search, and it looks for the first even position where the two differ.

Keep two positions, `lo` and `hi`, around the cells that can still hold the single value. Take the middle, `mid`. If it is odd, step back one to the even position. Compare there. If the two are equal, move `lo` past both. If they differ, move `hi` onto the even position, which may be the single value itself.

The picture below runs this on the fourth example. Watch the first look: it crosses out four cells and reads only one of them. On the second look, the even position is the single value itself, and `hi` moves onto it, then stays there.

<figure data-figure="halve"></figure>

### Why nothing is missed

`lo` moves only past cells that are all in pairs. `hi` moves only when nothing after it can be the single value. So the single value always stays between them. Every look shrinks the range, and when `lo` and `hi` meet, one cell is left.

There is always a next cell to compare with. While `lo` is before `hi`, the middle is before `hi` too.

### The trap

Comparing from an odd middle breaks the rule. At an odd position before the single value, the partner is the cell before, so the value after it differs. That looks like "the single value is here or before", when it is really further on. The picture below runs this mistake on the list `2, 2, 5, 8, 8`.

<figure data-figure="parity-trap"></figure>

### Cost

Each look rules out about half of the range. A list of 99,999 values needs at most 16 looks, where the walk can need 49,999. That is O(log n) time. Only a few positions and values are kept, so it is O(1) space.
