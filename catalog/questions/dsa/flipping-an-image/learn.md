## Pattern

Two pointers from the ends of each row, working towards the middle, with a change applied as the cells move.

## Key insight

Reversing a row swaps each cell with its mirror image. So you can swap a pair and invert both cells in one step, and each cell gets the right change once. A row with an odd length has a middle cell that is its own mirror, and it still needs its own change.

## Questions that lead there

1. When you reverse a row, which cell ends up where?
2. Can you do the reversal and the inversion for two cells at the same time?
3. What happens to the pointers in a row with an odd number of cells?
4. Does the middle cell of an odd row change when the pointers meet?
5. What is the answer for a grid holding a single 0?
6. Does your loop check the middle cell at all?

## Traps

- **The middle cell.** Ask: "What is the result for a one by one grid holding 0?" Let them run `one-cell-zero`.
- **Forgetting the flip.** Ask: "Which cell is at the left after the row is flipped?" Let them run `lopsided-row`.

## Prerequisites

- Looping over a two-dimensional list.
- Two pointers moving towards each other.
- Using 1 minus a 0 or 1 value to invert it.
