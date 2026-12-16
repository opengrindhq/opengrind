## Scan the list

The list was sorted once, but you don't know where it was cut. So the target could be anywhere.

The simplest answer is to look at each value from the front. Stop at the first match. If you reach the end, return -1.

The picture below walks the first example, looking for 2. Each value that doesn't match gets crossed out.

<figure data-figure="scan"></figure>

This is correct for any rotation, and fast enough at these sizes. But it looks at one value at a time. The question asks for O(log n), so each look must throw away half the list.

Time is O(n) and space is O(1).

## Find the ordered side, then keep the side that holds the target

Halving a list suggests binary search: look at the middle, then keep one half. An ordinary binary search assumes the whole list is sorted. Here it isn't.

In the first example, the first middle is 4. The target 2 is smaller, so the search goes left and crosses out the rest. The next middle is 13. The target is smaller again, but it sits to the right.

<figure data-figure="plain"></figure>

So the middle value alone can't pick a side. The list still has a lot of order, though. Rotation leaves at most one place where the values drop.

Cut the list at the middle. That one drop can only be on one side. The other side climbs all the way.

<figure data-figure="shape"></figure>

That climbing side is easy to reason about. Its two ends are its smallest and largest values. If the target lies between them, keep that side. Otherwise the target can only be in the other side.

To find the climbing side, compare the left end with the middle. If the left end is not bigger, the left side climbs. Otherwise the right side does.

Step through the first example below. The shaded cells are the ones still in play, and the brace marks the ordered side.

<figure data-figure="halve"></figure>

The first look finds 4, and the right side runs from 4 to 9. The target is not in that range, so we keep the left. Then the middle is 13, and the left side runs from 11 to 13. The target is not there either, so we keep the right. One value is left, and it is the target.

**Why it is correct.** Any stretch of a rotated list has at most one drop, so one side always climbs. We drop a side only when the target cannot be in it. So the target, if present, never leaves the window.

**Two traps.** The left end belongs in its range, so test `nums[lo] <= target`. Leaving it out fails `unrotated-hit-first`, where the target is the very first value.

Also compare the left end with the middle using `<=`. With two values, the middle is the left end. A strict `<` then fails `two-elements-high`.

**Cost.** Each look halves the window, so 5,000 values need at most 13 looks. That is O(log n) time. We keep only a few positions, so space is O(1).
