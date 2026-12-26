## Try every triple

Whether a divider is right depends on the other two. No single position tells you anything alone.

So try every choice of three dividers, and compare the four sums each one leaves. The picture below does that for the third example. Seven values allow only one choice. Watch the last piece.

<figure data-figure="one-choice"></figure>

Adding each piece value by value would be slow. Instead, add the list up once from the left, and keep every total along the way. The picture below fills those running totals for the first example. Its last step reads the sum of a piece with one subtraction.

<figure data-figure="add-once"></figure>

These running totals are called prefix sums. They make each choice quick to check, but there are far too many choices. A list of 1,000 values has about 164 million of them. That is O(n³) time and O(n) space.

## Fix the middle and match both sides

Fix the middle divider first. Now the left divider affects only the first two pieces, and the right divider only the last two. So each side can be worked out alone.

A left divider is useful only when its two pieces have equal sums. Call that sum a target. Collect the targets from every left divider, without looking at the right side.

The picture below does this for `[3, 1, 1, -3, 5, 8, 4, -1, 2, -3, 5]`, with the middle divider at position 5. Watch which lines leave a target.

<figure data-figure="left-side"></figure>

Next, try every right divider. Its two pieces must match each other, and their sum must be a target. Both tests are needed, and the picture below has a line that fails each one.

<figure data-figure="right-side"></figure>

The grid has nine pairs of dividers. We tried three left dividers and three right ones, and never took the pairs one by one. The targets go in a hash set, which answers "is this sum a target?" in one step.

### Why nothing is missed

Suppose some choice of dividers works. We try its middle divider at some point. Its left divider leaves two equal pieces, so their sum becomes a target. Its right divider then leaves two pieces with that same sum, so we find it.

Nothing false gets through either. A target means the first two pieces match. The right side adds two more pieces with the same sum.

A tempting shortcut matches the pieces in pairs: first with fourth, second with third. The picture below runs it on `[1, 0, 2, 0, 2, 0, 1]`.

<figure data-figure="matched-pairs"></figure>

The bounds matter too. Each side of the middle divider needs at least three values: a piece, a divider and a piece. So the middle runs from position 3 to `n - 4`. A list of fewer than seven values has no such position, and the answer is `False`.

### Cost

One middle divider tries fewer than `n` left and right dividers in total. There are fewer than `n` middles, so this is O(n²) time. For 1,000 values that is about a million tries, not 164 million choices. If a middle leaves no target, we skip its right side.

The running totals and the targets each hold at most about `n` numbers, so the space is O(n).
