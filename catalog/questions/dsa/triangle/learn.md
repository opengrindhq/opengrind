## Pattern

A table filled from the bottom up, where each cell depends only on the two cells just below it.

## Key insight

Once you know the cheapest total from each number in a row down to the bottom, every number above needs only its own value and the smaller of the two totals under it. Working from the bottom keeps one pass enough, and one row of totals is all you need to keep.

## Questions that lead there

1. Take the top number and one walk. What decides the total at the end of that walk?
2. If you always take the cheaper step, what can that step force on the rows after it?
3. Start from the bottom row. If you knew the cheapest total from each number in the row below to the bottom, what would you need for a number above it?
4. Does a number ever need a number further along its row than the two that touch it?
5. Which row do you need to keep at any moment? Can one list hold it and be updated in place?

## Traps

- **Taking the cheaper step.** Ask: "What can that small number force on the row after?" Let them run `greedy-trap`.
- **Taking the cheapest number in the row below.** Ask which numbers actually touch the one they are working on. Let them run `adjacency-trap`.
- **Leaving out the number itself.** Ask what the total is when the triangle has one number. Let them run `single-negative`.

## Prerequisites

- Lists of lists, and reading a value by its row and position.
- Overlapping pieces: an answer for a small part of the triangle is reused by every walk that reaches it.
