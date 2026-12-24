## Check every pair

The two ends of the list are the farthest apart, but the first value may be higher than the last. Then the answer can sit anywhere inside.

The simplest way is to check every pair. Take each position `p` as the left side. Look at every later position `q`, and keep the farthest one with `nums[p] <= nums[q]`.

The picture below does this on the first example. Its grid has a cell for every pair: the row is `p`, the column is `q`. Each step fills one row, and green marks the widest ramp in it.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 50,000 positions make over a billion pairs. That is O(n²) time, which is too slow, and O(1) space.

## Keep the starts, then scan from the right

Look at position 2 of the first example, which holds 6. Position 1 holds 3 and comes earlier. Any value that is at least 6 is also at least 3. So every partner of position 2 also fits position 1, and the spread is one wider.

**A position is worth starting from only if it is lower than every value before it.** We call those positions the starts.

The picture below finds them, from left to right. Watch the grid: each position that is not a start loses its whole row.

<figure data-figure="useful-starts"></figure>

Each start is lower than the one before it. So the last start kept is always the lowest, and the easiest to pair.

Now find the farthest partner of each start. Walk `q` from the right end, so far positions come first. Each `q` tries the lowest start:

- **The start is no higher than `nums[q]`.** They make a ramp, so measure the spread. No position farther right fitted this start, so this is its widest ramp. Drop it and try the next start.
- **The start is higher than `nums[q]`.** Every other start left is higher still, so `q` can stop.

The picture below runs this. Green is a pair we measure. Compare it with the first grid: the same three cells are green, and all the others are ruled out.

<figure data-figure="scan-from-right"></figure>

We add starts at one end and take them off the same end, so they form a stack. Its values only fall from bottom to top, which makes it a monotonic stack.

One position may take several starts off. The picture below shows it on `[13, 4, 17, 3, 9, 15, 2, 11, 6]`, one start at a time. Position 8 pairs with three starts, and each spread is wider than the one before.

<figure data-figure="several-starts"></figure>

### Why nothing is missed

The widest ramp must begin at a start, because any other left position is beaten by an earlier one. Each start is measured with the farthest position it fits. A start still left at the end fits no later position at all.

Two slips break this:

- **Leaving out ties.** Equal values make a ramp. On `[8, 2, 8]`, writing `<` in the scan gives 1. The right answer is 2.
- **Squeezing in from both ends.** This moves one end inward each time, and it drops the right end when the left value is higher. On the list of nine values above, it drops position 8 at once, because 13 is higher than 6. Position 1 needed it. The result is 5, and the right answer is 7.

### Cost

Each position is added at most once and taken off at most once. Each `q` also makes at most one check that fails. So both loops together take O(n) time.

If the list always falls, every position is a start. So the stack takes O(n) space.
