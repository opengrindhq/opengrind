## Pattern

A sliding window: a run that grows on the right and shrinks on the left, with its counts of even and odd numbers kept up to date.

## Key insight

Taking in a number raises one count and leaves the other alone, so the score never falls. Once a window reaches k, a later end only makes it longer, and its start is finished. Drop the left number and never go back.

## Questions that lead there

1. Show `question`. What is the score of the first three numbers? Can you find a short run that reaches k?
2. How would you find the shortest with no cleverness at all? Show `every-start`, then step through it.
3. Why can each walk stop at the first run that reaches k?
4. Look at two walks next to each other. Which numbers does the second one count again?
5. You take one more number into a run. Can its score go down? Why not?
6. A run has just reached k. Is there any reason to keep its start? Show `window`, then step through it.
7. You know both counts of a run. How do you get the counts of the same run without its first number?
8. The score has fallen below k. Could a shorter run with the same end still reach it?
9. There is a loop inside a loop. How many times can one number come in, and how many times can it leave?

## Traps

- **Stopping at the first run that reaches k.** Show the first-fit picture and ask what is wasted on the left. Let them run `first-fit-trap`.
- **Dropping only one number for each one taken in.** The last number can make many earlier ones unnecessary. Let them run `skewed`.
- **Recording the length after the drop.** What is left may no longer reach k. Let them run `two-mixed`.
- **Returning 0 when nothing fits.** Ask what a list of only odd numbers scores. Let them run `odds-only`.

## Prerequisites

- Arrays and positions counted from zero.
- Telling even from odd with the remainder after dividing by two.
