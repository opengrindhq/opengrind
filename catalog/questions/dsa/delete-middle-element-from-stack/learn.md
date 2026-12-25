## Pattern

Work out a position by counting, then copy a list without the element there.

## Key insight

Take one element off each end until one or two are left. Each round takes one element from below the middle, so the number of rounds is the middle's position. That number is `(n - 1) / 2`, rounded down, for odd and even `n`.

## Questions that lead there

1. Show `question`. Which end is the bottom? Which of the two middles do we remove?
2. How could you find the middle by hand, without any formula?
3. Show `pairs`, then step through it. Before the fourth stage, ask which element left in each row is the middle.
4. How many elements were taken from below each middle? What does that say about its position?
5. How many rounds does a stack of `n` elements take? Why does rounding down work for an even `n`?
6. Show `copy`, then step through it. Before each step, ask whether the element is copied, and at which position it lands.
7. What does the code do with a stack of one element?
8. Someone halves `n` instead of `n - 1`. Which stacks still come out right? Show `second-middle` and step to the end.

## Traps

- **Removing the second middle.** Ask which of the two middles comes first from the bottom. Let them run `even-middle-trap`: 4 is gone and 9 is still there.
- **Looking for the value instead of the position.** Ask what happens when the middle's value is also at the bottom. Let them run `repeats-even`: the bottom 6 is removed instead of the middle one.
- **Skipping every element equal to the middle.** Ask how many elements may go. Let them run `all-equal-seven`: nothing is left.

## Prerequisites

- Reading a list by position, with a loop.
- Division that rounds down.
- What the bottom and the top of a stack are.
