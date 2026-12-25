## Scan the right side for each position

The largest value after a position can be anywhere: right beside it, or at the far end. One look at the neighbour can't settle it.

The simplest way is to look at everything. For each position, go through every value after it and keep the largest. Start that largest at -1, so the last position, with nothing after it, gets -1.

The picture below runs this on the fourth example, one position at a time. The grid has a cell for every look. Its row is the position asking, and its column is the later position it looks at.

<figure data-figure="every-look"></figure>

It is correct, because no later value is skipped. But watch the grid: each row looks at the same values as the row above, except one. For 10,000 values that makes about 50 million looks. The time is O(n²). The new list takes O(n) space, and nothing else grows.

## Walk from the right with a running largest

Take two positions side by side. Everything after the left one is the right one's own value and everything after the right one. So if the right one already has its answer, the left one needs a single comparison.

That means the right end must go first. The picture below fills the answers from right to left. Watch the two coloured boxes: blue is the value next door, orange the answer next door. The larger one wins, and the rest of the grid row is never looked at.

<figure data-figure="one-new-value"></figure>

In code, one variable is enough to carry this along. `best` holds the largest value passed so far, and it starts at -1. At each position, do two things in this order:

1. Write `best` into the result.
2. Raise `best` to the position's own value, if that is larger.

The picture below walks the same example this way. The blue part is everything after the current position. Watch the green line at its largest value: that is the number written.

<figure data-figure="walk-left"></figure>

This is called a suffix maximum: the largest value in the part of the list from some position to the end.

### Why it is correct

When we reach a position, we have passed exactly the values after it. So `best` is the largest of those, or -1 if there are none. That is the answer the question asks for.

The order of the two steps matters. Raise `best` first, and the position counts its own value. On `arr = [9]` that mistake returns `[9]`, but the answer is `[-1]`.

### Cost

The loop visits each position once and makes one comparison there, so this is O(n) time. The new list takes O(n) space. Besides it, we keep only `best` and the position.
