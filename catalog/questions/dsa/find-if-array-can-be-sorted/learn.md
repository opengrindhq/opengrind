## Pattern

Neighbours that may be rearranged among themselves, with a check on the order that is left over.

## Key insight

Two numbers with different set-bit counts never change places, so the pattern of counts is fixed. Inside each run of equal counts, any order is possible. So sort each run and check the whole array.

## Questions that lead there

1. Which two neighbours can ever trade places?
2. If a number with one set bit sits before a number with two set bits, can they ever swap? What does that fix about the array?
3. Inside a stretch of numbers that all have the same set-bit count, what orders can you reach?
4. What would the array look like if every such stretch were sorted?
5. How would you check that the result is in order?

## Traps

- **Counting binary digits instead of set bits.** Ask: "Do 3 and 2 have the same number of set bits?" Let them run `trap-bit-length`.
- **Letting a number pass one with a different count.** Ask: "Can a number with one set bit ever move past one with three?" Let them run `trap-global-groups`.
- **Stopping after one pass of swaps.** Ask: "Does one pass move the smallest value all the way to the front?" Let them run `trap-single-pass`.
- **Assuming unequal counts can swap.** Ask: "Can 3 and 1 change places?" Let them run `pair-blocked`.

## Prerequisites

- Binary representation and counting set bits.
- Sorting a list and comparing neighbours.
