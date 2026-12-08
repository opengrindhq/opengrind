## Pattern

Keep only the left positions that could start a ramp, then pair them with right-hand positions in one sweep.

## Key insight

An earlier position with a value no bigger than a later one's makes a wider ramp that reaches everything the later one does. So only positions lower than everything before them can be useful starts, and those starts fall in value as they go right.

## Questions that lead there

1. Write the brute force for a short list. How many pairs does it check at 50,000 positions?
2. Suppose position 0 holds 4 and position 2 holds 10. Could position 2 ever start a wider ramp than position 0?
3. Which left positions can still be the start of the widest ramp?
4. Once you have those starts, which right-hand positions can each of them pair with? Are the starts sorted by value?
5. When you walk from the right, which start should a position try first? When can you drop a start for good?

## Traps

- **Counting a tie as no ramp.** Ask whether equal values count as a pair. Let them run `equal-pair-trap`.
- **Squeezing in from both ends.** Ask what happens to a good right end when it is too low for the current left one. Let them run `squeeze-trap`.
- **Only looking at the ends.** Ask where the widest pair sits. Let them run `inside-run`.

## Prerequisites

- Arrays and a single pass over them.
- A list you can push onto and pop from.
