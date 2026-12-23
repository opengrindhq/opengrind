## Scan every value

The list was sorted once, but you don't know where it was cut. So the smallest value could be anywhere.

The simplest way is to read every value and keep the smallest so far. The picture below runs this on the fourth example. Watch the orange line: it falls when a smaller value turns up.

<figure data-figure="scan"></figure>

This is correct for any list, sorted or not. That is also its weakness: it never uses the order. It takes O(n) time and O(1) space.

## Shrink the range from both ends

A rotated sorted list climbs, or stays level, everywhere but one place. There a value is smaller than the one before it: the drop. The smallest value sits right after the drop. If there is no drop, the first value is the smallest.

The last value tells us which side of the drop we are on. The picture below draws a line at that height on the first example.

<figure data-figure="last-value"></figure>

So keep two positions, `lo` and `hi`, for the part of the list that can still hold the answer. Look at the middle, and compare it with the value at `hi`.

- **The middle is bigger:** the drop is after the middle, and so is the smallest value. Move `lo` past the middle.
- **The middle is smaller:** no drop lies between them, so nothing after the middle is smaller. The middle may be the answer, so move `hi` onto it.

If all values were different, these two cases would be enough. This is a binary search, and each look would halve the range.

### When the middle equals the last value

Repeated values add a third case. Say the middle and the last value are both 3. The picture below shows two lists that match, with the smallest value on different sides of the middle.

<figure data-figure="tie"></figure>

So a tie can't tell us which side to keep. But the last cell alone is safe to drop, because the middle holds the same value. Move `hi` down by one and look again.

The picture below runs all three cases on the fourth example. The first look is a tie. Watch how dropping one cell lowers the line, and the next look can cross out three.

<figure data-figure="shrink"></figure>

### Why nothing is missed

The range from `lo` to `hi` always holds a copy of the smallest value. Without a tie, we drop only cells that can't be the smallest, or that have an equal or smaller value left in range. On a tie, we drop one value and keep its equal at the middle.

The middle is always before `hi`, so every look shrinks the range. The loop ends on one cell, and that cell holds the smallest value.

### The trap

It is tempting to treat a tie like the "smaller" case, and move `hi` onto the middle. The picture below runs that mistake on the same list.

<figure data-figure="tie-trap"></figure>

It returns 3 instead of 1. The test `hidden-min-among-equals`, the list `1, 1, 1, 0, 1`, catches it too.

### Cost

Without ties, each look halves the range. That is O(log n) time.

A tie drops only one cell. If all 5,000 values are the same, every look is a tie, and the search takes 4,999 looks. So the worst case is O(n), the same as the scan.

No method can avoid that. In a list of 1s with a single 0, the 0 could be at any position, and every 1 you read looks the same.

Only a few positions and values are kept, so space is O(1).
