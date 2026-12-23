## Scan every value

The list was sorted once, but you don't know where it was cut. So the target could be anywhere.

The simplest answer is to look at each value from the front. Stop at the first match. If you reach the end, return false.

The picture below walks the first example, looking for 2. Each look crosses out one position.

<figure data-figure="scan"></figure>

This is correct for any list, sorted or not. That is also its weakness: it never uses the order. It takes O(n) time and O(1) space.

## Halve the window, trimming equal ends

Binary search looks at the middle and keeps one half. To do that here, we must know what a half can hold.

Rotation leaves at most one place where the values drop. Cut the list at the middle, and that drop is on one side at most. The other side is in order, so its two ends are its lowest and highest values.

To find the ordered half, compare the left end with the middle:

- **The left end is smaller:** the left half is in order.
- **The left end is larger:** the drop is on the left, so the right half is in order.

If the target is in the ordered half's range, keep that half. If not, keep the other one.

In the picture below, watch whether the orange line at the target's height meets the blue box.

<figure data-figure="halves"></figure>

The scan took five looks at this list. Halving took two.

### When the left end equals the middle

Repeated values add a third case. Say the left end, the middle and the right end are all 2. The picture below shows two lists that match, with the target 1 in different halves.

<figure data-figure="tie"></figure>

So a tie can't tell us which half to keep. It does tell us one thing. The middle isn't the target, or we would have stopped. The left end has the same value, so it isn't the target either. Drop the left end alone and look again.

The picture below runs this on the upper list, the fourth example. Watch the tie at the first look, and the blue box at the second.

<figure data-figure="trim"></figure>

### Why nothing is missed

A tie drops one value that we know isn't the target.

Without a tie, we may drop the ordered half. Then the target is outside its range, so it isn't there.

Or we drop the other half, because the target is in the ordered half's range. A copy of the target could still be in the part we drop. But then the target equals the far end of the ordered half, and that end stays. We only need one copy.

So false can be trusted. The second example looks for 5, which is missing.

<figure data-figure="missing"></figure>

### Two traps

The rule for distinct values treats a tie as "the left half is in order". On `duplicates-trap`, the list is `[1, 0, 1, 1, 1]` and the target is 0. That rule drops the left half, and the 0 goes with it.

Guessing that a tie means the whole left half is one value fails on the same test.

### Cost

With few ties, each look rules out about half of what is left. That is O(log n) time.

A tie rules out only one position. If all 5,000 values are the same and the target is another number, every look is a tie, and the search takes 5,000 looks. So the worst case is O(n), the same as the scan.

No method can avoid that. In a list of 1s with a single 0, the 0 could be at any position, and every 1 you read looks the same.

We keep only a few positions and values, so space is O(1).
