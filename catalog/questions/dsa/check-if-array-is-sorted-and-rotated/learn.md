## Pattern

One pass that compares neighbours, reading the array as a circle and counting where it falls.

## Key insight

A shift reads the same circle from another place, and leaves out one pair of neighbours. So it can hide one drop, never two. The list is a shifted sorted list exactly when the circle has at most one drop.

## Questions that lead there

1. Show `question`. Which values moved, and did their order change?
2. How would you find the answer with no cleverness at all? Show `every-shift`, then step through it.
3. How much work is that for a list of `n` values? What gets read again and again?
4. Join the last value back to the first to make a circle. What does a shift change in that circle?
5. Which pair of neighbours does a shifted row leave out? Show `one-hidden`, then step through it.
6. So how many drops can the circle have if some shift is sorted?
7. With just one drop, where should the sorted row start? Show `count`, then step through it.
8. Two neighbours are equal. Is that a drop, and why not?
9. What if the circle has no drop at all?
10. Which pair is easiest to forget in the code? Show `second-drop`, then step through it.

## Traps

- **Forgetting the pair from the last value to the first.** Ask: "Is every pair of the circle counted?" Let them run `two-drops-trap`.
- **Allowing no drop inside the list.** That accepts only a list that is already sorted. Let them run `no-wrap-trap`.
- **Counting equal neighbours as a drop.** Ask whether a sorted list may repeat a value. Let them run `equal-pair`.

## Prerequisites

- Comparing neighbours in one pass over an array.
- The remainder operator, to step from the last position back to 0.
