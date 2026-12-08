## Pattern

Splitting a list into three groups in one pass, by moving values to the edges of the unknown middle.

## Key insight

Keep the edges of the finished zones as you go. The scan only ever looks at the unknown middle, and each value is either left in place, or swapped into the zone it belongs to.

## Questions that lead there

1. What do you know about the value at the scan position before you look at it?
2. When the scan finds a two, where should that value go, and what does the scan do next?
3. Why can the scan skip past a one without changing anything?
4. Does a value swapped in from the back still need checking?
5. Where should the last position of the unknown middle be, to reach every value?

## Traps

- **Moving the scan after a swap to the back.** Ask whether the value that came in has been checked. Let them run `swapped-in-zero`.
- **Stopping one value early.** Ask whether the last position in the unknown middle is ever looked at. Let them run `last-slot-unchecked`.

## Prerequisites

- Swapping two entries of a list.
- Loop invariants: what is true before and after each step.
