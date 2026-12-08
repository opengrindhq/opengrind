## Pattern

Fill a grid one row at a time, where each row is a run of consecutive numbers and the direction of each row depends on its position.

## Key insight

Row r, counting rows from 0, holds a block of n consecutive numbers that starts at r times n plus 1. Only the direction changes from row to row, so each row needs its start and one flip.

## Questions that lead there

1. Which number is the first one in row 1? In row 2?
2. If you write every row the same way, what goes wrong?
3. Look at the direction of the first row and the second row. Is there a pattern?
4. Can you compute a row's numbers from its index alone?

## Traps

- **Plain row order.** Ask which way the second row should read. Let them run `two-rows`.
- **Reversing every row.** Ask whether the first row should change. Let them run `three-rows`.
- **Numbering from zero.** Ask what the smallest number in the grid is. Let them run `min-size-one`.

## Prerequisites

- Nested loops over rows and columns.
- Building strings by joining values with a separator.
