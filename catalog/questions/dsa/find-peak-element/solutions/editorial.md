## Scan for the first drop

A peak must beat the values on both sides, and the list is in no order. You can't tell from one value where a peak is.

The simplest way is to walk from the left. Compare each value with the one after it. While the next value is bigger, the list is climbing, and the current value is not a peak.

The first value that is bigger than the next one is a peak. The walk climbed all the way to it, so the value before it is smaller too. If the list drops at once, the first value is the peak, because nothing comes before it. If the list never drops, the last value is the peak.

The picture below walks the fourth example. Each look crosses out one cell, until the first drop.

<figure data-figure="scan"></figure>

This is correct, but a list that climbs to the end takes a look at every pair. That is O(n) time and O(1) space. The question asks for O(log n), so each look must rule out about half the list.

## Halve the range towards the climb

Start in the middle instead of at the left. Compare the middle value with the one after it. In the fourth example they are 3 and 6, so the list climbs there.

<figure data-figure="one-look"></figure>

A climb can't go on for ever. It turns down somewhere, or it reaches the end of the list. Either way it makes a peak, so the side it climbs towards must hold one.

This halving is binary search. The list isn't sorted, and it doesn't have to be. We only need a test that says which half is sure to hold an answer.

Keep two positions, `lo` and `hi`, around the cells that must still hold a peak. Start with the whole list, and look at the middle, `mid`:

- **The next value is bigger.** The list climbs, so a peak lies after `mid`. Move `lo` to `mid + 1`.
- **The next value is smaller.** The list falls. Seen from the right, that is a climb towards `mid`, so a peak lies at `mid` or before it. Move `hi` onto `mid`.

Stop when `lo` and `hi` meet. That cell is a peak.

The picture below runs this on the fourth example. Watch the first look: it crosses out 7, which is a peak too. That is fine, because we need only one, and the half we keep is sure to have one.

<figure data-figure="halve"></figure>

The scan returned position 2 and this returns position 5. Both are accepted.

### Why a peak is always in range

The cells just outside `lo` to `hi` are always lower than the end cells beside them. At the start that is the rule about the places past the list. After a climb, `lo` sits on a value bigger than the one before it. After a fall, `hi` sits on a value bigger than the one after it.

So the range is always a small list with the same rule as the whole one, and it must have a peak. When one cell is left, it beats both of its neighbours.

### The trap: dropping the middle

On a fall, `hi` must move onto `mid`, not one before it. The middle may be the peak. Take 1, 3, 9, 4, 2, 1. The first middle is 9, the only peak. The picture below runs the version that skips it.

<figure data-figure="skip-trap"></figure>

It returns position 1, where 3 has 9 after it.

### Cost

Each look halves the range, so 1,000 values need at most 10 looks. That is O(log n) time. Only a few positions and values are kept, so space is O(1).
