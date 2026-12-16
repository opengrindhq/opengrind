## Scan the list

The list was sorted once, but you don't know where it was cut. So the target could be anywhere.

The simplest answer is to look at each value from the front. Stop at the first match. If you reach the end, return -1.

The picture below walks the first example, looking for 2. Each look crosses out one cell.

<figure data-figure="scan"></figure>

This is correct for any rotation, and fast enough at these sizes. But a look that fails says nothing about the other values. The question asks for O(log n), so each look must rule out about half the list.

Time is O(n) and space is O(1).

## Find the ordered side, then keep the side that holds the target

Halving a list suggests binary search: look at the middle, then keep one half. An ordinary binary search assumes the whole list is sorted. Here it isn't.

In the first example, the first middle is 4. The target 2 is smaller, so the search goes left. The next middle is 13. The target is smaller again, so it goes left again. But the 2 sits to the right of 13, and it gets crossed out.

<figure data-figure="plain"></figure>

So the middle value alone can't pick a side. The list still has a lot of order, though. Rotation leaves at most one place where the values drop.

Cut the list at the middle, and that one drop can be on only one side. The other side climbs all the way.

<figure data-figure="shape"></figure>

The climbing side is the one you can judge. Its two ends are its lowest and highest values, so they give everything it can hold. The blue box below is that range, 4 to 9.

Say the target is 6. Its line runs through the box, so 6 can only be in the blue side. Every other value is below 4 or above 9. Keep the blue side and drop the rest, with the middle.

<figure data-figure="range"></figure>

A target outside the box is just as clear. It can't be in the blue side, so that side goes and the rest stays.

To find the climbing side, compare the left end with the middle. If the left end is bigger, the drop is between them, so the right side climbs. Otherwise the left side does.

Step through the first example below, looking for 2 again. Watch whether the orange line at its height meets the blue box.

<figure data-figure="halve"></figure>

The first box runs from 4 to 9 and the second from 11 to 13. The line for 2 misses both, so each time the whole blue side goes. The only value left is the target.

### Why nothing is missed

We cross out the climbing side only when the target is outside its range. We cross out the other side only when the target is inside that range, and then no value elsewhere can equal it. So the target, if present, is never crossed out.

That is also why -1 can be trusted. The third example looks for 6, which isn't there. Three looks rule out all six positions, where a scan needs six.

<figure data-figure="missing"></figure>

### Two traps

The left end belongs in its range, so test `first <= target`. Leaving it out fails `unrotated-hit-first`, where the target is the very first value.

Also compare the left end with the middle using `<=`. With two values, the middle is the left end. A strict `<` then fails `two-elements-high`.

### Cost

Each look at least halves what is left, so 5,000 values need at most 13 looks. That is O(log n) time. We keep only a few positions and values, so space is O(1).
