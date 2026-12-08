## Pattern

Build the answer one row at a time, and drop a partial answer as soon as it can't be completed.

## Key insight

Each queen takes one column and two diagonals. Keep those taken, and every new row only has to check squares that are still free. When a row has no free square, the partial placement is a dead end: undo the last queen and try its next square.

## Questions that lead there

1. How many boards are there to check if you try every column in every row?
2. After you place a queen, which other squares does it take away?
3. How could you tell at a glance whether a column or a diagonal is taken?
4. What happens when the next row has no free square left?
5. Where do you go next, and what must you undo first?

## Traps

- **Returning the first board.** Ask how many boards four queens have. Let them run `four-queens`.
- **Checking only the row above.** Ask whether a queen two rows up can share a column with the new one. Let them run `seven-queens`.
- **Forgetting to undo.** A placement left behind spoils every later board. Let them run `eight-queens`.

## Prerequisites

- Recursion, and how a call returns to its caller.
- Sets or arrays used as a quick lookup.
