## Pattern

A search over the ways to split a string, where a branch is dropped as soon as it can't succeed.

## Key insight

Each piece only grows as digits are added to it, so once the running total passes the target, every longer piece on that branch fails too. Dropping that branch early keeps the search small.

## Questions that lead there

1. How many ways are there to cut a 7-digit string into pieces?
2. For one number, do you need every cut that works, or just one?
3. If the running total already passes the number, can adding more digits help?
4. What has to be true of the pieces before a branch can count as a match?
5. When a branch fails, how do you go back and try the next choice?
6. Where in the walk should you compare the running total with the target?

## Traps

- **Digit sums.** Ask whether each piece must be a single digit. Let them run `ten-and-zero`.
- **Only two pieces.** Ask whether a square can need a third cut. Let them run `three-pieces`.
- **The whole square as one piece.** Ask what the rule says when there is only one piece. Let them run `one`.

## Prerequisites

- Recursion, and returning from a failed choice to try the next one.
- Reading a run of digits as a number, using place value.
- Pruning a search when a bound is passed.
