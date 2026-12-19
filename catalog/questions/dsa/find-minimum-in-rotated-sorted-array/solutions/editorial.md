## Scan for the drop

The list was sorted, then cut and put back together. You don't know where the cut is.

The list still climbs everywhere but one place. There, a value is smaller than the one before it: the drop. The value right after the drop is the smallest, because the values moved to the front were the biggest ones.

So walk the list from the second value, and compare each value with the one before it. The first value that is smaller is the answer. If there is no drop, the list was never moved, and the first value is the smallest.

The picture below walks the first example. A value with a smaller one before it can't be the smallest, so each look crosses out one cell.

<figure data-figure="scan"></figure>

This is correct, but each look rules out one cell, so a drop near the end takes a look per value. That is O(n) time and O(1) space, and the question asks for O(log n). Each look must rule out about half the list.

## Halve the range by comparing with the last value

Binary search looks at the middle, then keeps one half. Here we need a test that says which side of the middle the drop is on.

The values moved to the front were the biggest. So every value before the drop is bigger than every value after it. In the first example, the line at the last value, 5, splits the list in two: above the line means before the drop.

<figure data-figure="one-drop"></figure>

Keep two positions, `lo` and `hi`, for the part of the list that still holds the smallest value. Start at both ends. Look at the middle, and compare it with the last value in the range, the one at `hi`.

- If the middle is above the last value: if the values from the middle to `hi` climbed, the last would be bigger. So the drop lies after the middle, and the smallest value with it. Move `lo` past the middle.
- If the middle is below the last value: a drop between them would put the middle above the last value. So the values climb from the middle to `hi`, and none after the middle is smaller. The middle itself may be the smallest, so move `hi` onto it, not past it.

Stop when `lo` and `hi` meet. That cell holds the smallest value.

The picture below runs this on the first example. Watch the orange line: once `hi` lands just after the drop, the line drops to 1, and every value before the drop stands above it.

<figure data-figure="halve"></figure>

Three looks settle nine values, where the scan took four and could take eight.

A list that was never moved has no drop. Every middle is below the last value, so `hi` walks down to position 0.

### Why nothing is missed

The smallest value is always between `lo` and `hi`. We cross out `lo` to the middle only when the drop, and the smallest value right after it, lie after the middle. We cross out the cells after the middle only when they are all bigger than the middle, which stays. The middle is always before `hi`, so every look shrinks the range, and the loop ends on one cell.

### Two traps

The test must use the last value, not the first. A list that was never moved, such as `full-turn`, has every middle above its first value. Comparing with the first value then moves `lo` right every time. It crosses out the smallest value on the first look and returns 5 instead of 1. The picture below runs that mistake on `full-turn`, a different list from the first example.

<figure data-figure="first-trap"></figure>

And `hi` must move onto the middle, not one before it. In `min-at-middle`, the list `4, 5, 1, 2, 3`, the first middle is 1, below 3. It is the smallest value. Moving `hi` below it loses the answer and returns 4.

### Cost

Each look halves the range, so 5,000 values need at most 13 looks. That is O(log n) time. Only a few positions and values are kept, so space is O(1).
