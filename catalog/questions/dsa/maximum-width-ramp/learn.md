## Pattern

Keep only the left positions worth starting from on a stack, then pair them with right positions in one walk from the right end.

## Key insight

A position is a useful start only if it is lower than every value before it. Walking from the right, the first position a start fits is its farthest partner, so that start is done.

## Questions that lead there

1. Show `question`. What makes a pair count, and what do we want from it?
2. How would you find the answer with no cleverness? Show `every-pair`, then step through it.
3. How many pairs is that for 50,000 positions?
4. Position 1 holds 3 and position 2 holds 6. Could the widest ramp ever start at position 2?
5. So which positions are worth starting from? Show `useful-starts`, then step through it.
6. Look at the values of the kept starts from left to right. Which one is the easiest to pair?
7. You want the farthest partner of each start. From which end should you walk?
8. A right position fits the lowest start. Can a later step give that start a wider ramp?
9. A right position is too low for the lowest start. Does it need to try the others? Show `scan-from-right`, then step through it.
10. Can one right position pair with more than one start? Show `several-starts`, then step through it.

## Traps

- **Leaving out ties.** Ask whether two equal values make a ramp. Let them run `equal-pair-trap`.
- **Squeezing in from both ends.** Ask what happens to a right position that is too low for the current left one, but not for a later one. Let them run `squeeze-trap`.
- **Trying only pairs that use an end of the list.** Ask whether the widest ramp must touch an end. Let them run `inside-run`.

## Prerequisites

- Arrays and a single pass over them.
- A stack: add and take off at the same end.
