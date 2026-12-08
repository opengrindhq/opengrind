## Pattern

A sorted list where the answer depends on where two blocks of values start and end.

## Key insight

Once the list is sorted, the negative values form one block at the front and the positive values form one block at the back. Each block's edge can be found by halving the range, so no value has to be counted one by one.

## Questions that lead there

1. Which values count toward the answer, and which are left out?
2. Where do the left-out values sit in a sorted list?
3. If you know where the negatives stop, how many negatives are there?
4. How would you count the positives the same way?
5. Do you need to look at every position to find the edge of a block?

## Traps

- **Counting zero.** Ask: "Is zero above zero, or below it?" Let them run `zero-padded`.
- **Stopping at the first zero.** Ask what comes after the zeros in a sorted list. Let them run `zero-padded`.
- **Counting one side only.** Ask: "What if every value is positive?" Let them run `single-positive`.

## Prerequisites

- Sorted lists, and what sorting says about where values sit.
- Halving a range to find an edge.
