## Pattern

A sliding window: a run that grows on the right and shrinks on the left, with its sum kept up to date.

## Key insight

Every number is positive. So once a run reaches the target, a later end only makes it longer, and its start is finished. Drop the left number, keep the rest of the sum, and never go back.

## Questions that lead there

1. Show `question`. Which run here reaches the target with the fewest numbers?
2. How would you find it with no cleverness at all? Show `every-start`, then step through it.
3. Why can each walk stop at the first run that reaches the target?
4. Look at two walks next to each other. Which numbers does the second one add again?
5. You have the sum of a run. How do you get the sum of the same run without its first number?
6. A run has just reached the target. Is there any reason to keep its start? Show `window`, then step through it.
7. The sum has fallen below the target. Could a shorter run with the same end still reach it?
8. When one big number arrives, how many numbers may have to leave?
9. There is a loop inside a loop. How many times can one number come in, and how many times can it leave?

## Traps

- **Dropping only one number.** Show the drop-one picture and ask which runs were never measured. Let them run `one-shrink-trap`.
- **Returning a length when nothing fits.** Show the none-reaches picture and ask what the best length holds at the end. Let them run `no-subarray-long-enough`.
- **Checking for an exact sum.** The sum only has to be at least the target. Let them run `spike-middle`.
- **Starting over at every number.** Ask how many additions that takes on the largest list. Let them run `all-ones-no-answer`.

## Prerequisites

- Arrays and positions counted from zero.
- Keeping a running sum.
