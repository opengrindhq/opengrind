## Pattern

Count how often each piece is used across many overlapping groups, instead of adding up each group.

## Key insight

For one position, the number of odd-length runs that cover it depends only on how many numbers lie on each side. So each value can be multiplied by a count, and no run needs adding up.

## Questions that lead there

1. How many odd-length runs are there for a short list, and what would each cost to add?
2. For one position, which runs of any odd length cover it?
3. Does the count change with the position, and what decides it?
4. Can you get the count from two numbers, one for each side?

## Traps

- **Stopping at length three.** Ask: "Which odd lengths does the statement allow?" Let them run `length-five`.
- **Rounding the count down.** Ask: "How many runs cover a list with one number?" Let them run `one-value`.

## Prerequisites

- Prefix sums or plain nested loops over a list.
- Counting pairs of positions, and halving a count that may be odd.
