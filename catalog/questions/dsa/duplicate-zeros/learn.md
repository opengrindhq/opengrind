## Pattern

Two pointers in one array, one reading and one writing, both moving from the back. Count first, so you know where the last value goes.

## Key insight

The slots between the read position and the write position are free, and there is one for each zero still waiting. So a write never lands on a value that has not been read.

## Questions that lead there

1. Show `question`. How many slots does a zero take in the result? Which values disappear, and why?
2. What would you do if the array could grow for a while? Show `insert-copies`, then step through it.
3. How many values does one insert move? What if the array is all zeros?
4. Look at the list just before the cut. How long is it, and why?
5. Can we skip the shifting and write each copy straight into the next slot? Show `from-front`, then step through it.
6. Values only move right. So which value can move first without landing on one that is still waiting?
7. Which slot does that last value belong in? What do you have to count to know?
8. Show `from-back`, then step through it. After each step, count the gray slots and the zeros still waiting. What do you notice?
9. Look at the second step. What happens to a zero when only one of its slots is inside the array?
10. What does it mean when the read position and the write position meet?

## Traps

- **Writing the copy over the next value.** Ask what was in that slot, and whether it had been moved yet. Let them run `overwrite-trap`.
- **Handling only the first zero.** Ask what the second zero does to the values after it. Let them run `second-zero-trap`.
- **Skipping a zero completely when one slot is past the end.** Ask whether its other slot is inside the array. Let them run `example-2`.
- **Writing past the end.** Ask where the last value goes in the final layout, and whether that slot exists. Let them run `zero-last`.

## Prerequisites

- Walking an array with an index, forward and backward.
- Copying a value leaves the old one where it was.
