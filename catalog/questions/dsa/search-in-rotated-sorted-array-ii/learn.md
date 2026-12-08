## Pattern

Searching a sorted order that has been rotated, where each step can throw away half of what is left.

## Key insight

At any middle position, at least one half is still in order. If the target fits inside the sorted half, keep that half. Otherwise keep the other one. Repeated values can hide which half is in order, but when the left end equals the middle, dropping only the left end loses nothing, since the left end is not the target. That keeps every step safe.

## Questions that lead there

1. If the array were not rotated, how would you search it in a few steps?
2. Take a middle position. Which side must be in order, whichever side the rotation fell on?
3. How can you tell which side is in order, from its ends?
4. When the left end and the middle hold the same value, what does that tell you?
5. If you drop the left end, can you lose the target? Why not?

## Traps

- **Using the textbook rule when values repeat.** Ask what the rule does when the ends and the middle all match. Let them run `duplicates-trap`.
- **Checking only the smallest and largest values.** Ask whether the array holds every value in between. Let them run `range-trap`.
- **Dropping the whole left half when its end equals the middle.** Ask whether everything between two equal values must be equal. Let them run `duplicates-trap`; a target in the last slot, `last-slot-trap`, checks the bounds.

## Prerequisites

- Sorted arrays, and why the middle of one tells you something.
- Loops that move two positions inward or outward.
