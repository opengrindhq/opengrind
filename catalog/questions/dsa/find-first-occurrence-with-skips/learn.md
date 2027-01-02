## Pattern

Jump search on an array with bounded steps: use how far off a value is to work out how many positions can be skipped.

## Key insight

A height changes by at most K per move. So a gap to H needs at least gap / K moves, rounded up, and every position nearer than that can't hold H.

## Questions that lead there

1. Show `question`. What are we looking for, and what does K promise about neighbours?
2. How would you find it with no cleverness at all? Show `check-each`, then step through it.
3. At the first position the height is 2 and H is 10. Could the next height be 10, if K is 3?
4. Show `fastest-climb` up to the gap. What is the tallest each later position could be? Now show the climb.
5. Which position is the first that could hold 10? Show the crossed-out ones.
6. How do you get that number of moves from the gap and K? What if the division isn't exact?
7. Must the height there be H? If it isn't, what do you do? Show `gap-skip`, then step through it.
8. What changes when the height is above H?
9. When does this walk end up looking at every position?

## Traps

- **Rounding the jump down.** A gap smaller than K gives a jump of 0, and the loop never ends. Let them run `example-1`.
- **Rounding down and adding one.** It goes one too far when K divides the gap exactly. Let them run `exact-gap-trap`.
- **Jumping by the gap itself.** That is only right when K is 1. Let them run `exact-gap-later`.
- **Leaving the gap signed.** A height above H then gives a jump of 0 or a jump backwards. Let them run `example-4`.
- **Cutting the row in half.** The heights aren't in order, so neither half can be dropped. Let them run `first-of-two`.

## Prerequisites

- Arrays and a single pass over them.
- Absolute value, and dividing integers with rounding up.
