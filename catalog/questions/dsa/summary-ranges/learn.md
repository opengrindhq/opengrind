## Pattern

A single pass that cuts a sorted list into blocks wherever a rule breaks.

## Key insight

In a sorted list with no repeats, one more than the current number is either right next to it or missing. If it is missing, or the list is over, the block ends here. You only need to remember where the block started.

## Questions that lead there

1. Show `question`. Which neighbours belong in the same block?
2. Take 13. Which number would have to be in the list for the block to go on?
3. The list is sorted. Where would that number be, if it were there?
4. It isn't there. Could it turn up later in the list?
5. So when is a block finished? Show `walk`, then step through it up to the first red cell.
6. What did you have to remember to write that block as text?
7. Step on to 15. How is a block of one number written?
8. What closes the last block, when there is no next number to look at? Show the last step.
9. What if each number were compared with the block's first number instead? Show `from-first`, then step through it.
10. Why can no other way of cutting the list give fewer blocks?

## Traps

- **Measuring from the first number.** Ask: "Is 3 compared with the block's first number, or with the number just before it?" Let them run `run-of-three`.
- **Losing the last block.** Ask what closes a block that runs to the end of the list. Let them run `lone-number`.
- **An arrow on a single number.** Ask how a block looks when its first and last number are the same. Let them run `all-gaps`.
- **Subtracting neighbours in 32 bits.** Ask what the gap between the smallest and largest 32-bit values does to a 32-bit integer. Let them run `full-range-ends`.

## Prerequisites

- Walking a list with an index and a loop.
- Building strings from numbers.
