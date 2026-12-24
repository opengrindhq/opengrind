## Pattern

Settling one item at a time from the largest down, when the only move turns over the top part of a list. It is called pancake sort.

## Key insight

A flip of the top `k` plates never moves the plates below them. So the bottom is the safe place to leave a finished plate, and the largest one belongs there. One flip brings it to the top, and a second drops it into place.

## Questions that lead there

1. Show `question`. If you turn over the top two plates of this stack, what do you get?
2. How could you find a list of flips with no cleverness at all? Show `every-order`, then step through it.
3. Three plates have 6 orders. How many do four have? And could we do this for 100?
4. Do we need the fewest flips? What does the limit of 10 flips a plate let us do?
5. Which plates does a flip of the top `k` leave alone? So where is it safe to leave a finished plate?
6. Which plate belongs at the bottom?
7. Only one plate can land at the bottom when you turn over the whole stack. Which one?
8. So what must happen first, if the largest plate is in the middle? Show `largest-first`, then step through it.
9. The largest plate is settled. What is left to do, and how is it the same as before?
10. How many flips can one plate need, at most?

## Traps

- **Using the index as the flip length.** Ask: "How many plates are above it, and does the flip include the plate itself?" Let them run `trap-short-flip`.
- **Treating a plate on top as settled.** Ask where the largest plate belongs. Let them run `trap-front-top`.
- **Turning over the whole stack every time.** Ask: "What happens to the plate you just settled?" Let them run `example-1`.

## Prerequisites

- Reversing part of a list.
- Finding a value's position in a list.
- Breadth-first search helps for the slow approach, but the fast one doesn't need it.
