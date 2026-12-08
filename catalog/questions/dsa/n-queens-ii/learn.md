## Pattern

Fill the board one row at a time, and undo a choice when the rows below cannot be finished.

## Key insight

Each queen rules out one column and two diagonals for the rows still to fill. Keeping those in sets makes each safety check a quick lookup. The search then never walks a branch that a placed queen has already ruled out.

## Questions that lead there

1. How many queens can share one row? What does that say about how many rows need a queen?
2. Given a partial board, which squares in the next row are still safe?
3. What does one placed queen take away from the rows below it?
4. What should the search do when a row has no safe square left?
5. How do you know a board is complete, and what do you add when it is?

## Traps

- **Mirror doubling.** Ask: "On a board with an odd width, can a solution be its own mirror image?" Let them run `odd-board-trap`.
- **Checking only the column.** Ask: "Can two queens on the same diagonal attack each other?" Let them run `two-board`.

## Prerequisites

- Recursion, and undoing a change when a branch fails.
- Sets for quick membership checks.
