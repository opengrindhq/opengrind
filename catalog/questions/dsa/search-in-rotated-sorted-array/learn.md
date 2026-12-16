## Pattern

Binary search on a rotated list: at each step one side of the middle is still in order, and its ends say which side to keep.

## Key insight

A rotated sorted list has at most one place where the values drop. Cut it at the middle, and the drop can be on only one side. The other side climbs, so its two ends give its whole range. If the target is inside that range, keep that side. Otherwise keep the other.

## Questions that lead there

1. Show `question`. What is the slowest way that surely works? What does it cost? Then step through `scan`. How much does one failed look rule out?
2. The task wants logarithmic time. What must each look at the list achieve?
3. Would an ordinary binary search work here? Step through `plain` and ask where it goes wrong.
4. Show `shape`. How many times can the values drop? Cut the list at the middle. What can you say about each side?
5. How do you tell which side only climbs, using the left end and the middle?
6. You know a side climbs. What is everything it can hold? Show `range` up to the blue box. Where can this target be, and what can go? What if the target were outside the box?
7. Step through `halve`. At each step, which side climbs, does the target's line meet the box, and what goes?
8. What if the target isn't there? Step through `missing`. Why can you trust the -1? What should the loop do when the left end passes the right end?

## Traps

- **Ignoring the rotation.** Ask: "Is the list still sorted from the first position to the last?" Let them run `rotated-pivot-hit`.
- **Leaving out the left end of the ordered side.** Ask: "Can the target be the very first value of that side?" Let them run `unrotated-hit-first`.
- **A strict comparison of the left end with the middle.** Ask: "With two values, which position is the middle?" Let them run `two-elements-high`.

## Prerequisites

- Binary search on a sorted list, including the loop bounds.
- Comparing values with less-than and greater-than.
