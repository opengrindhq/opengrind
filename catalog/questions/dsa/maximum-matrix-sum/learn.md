## Pattern

Look for a quantity that a move cannot change, then find the best state that keeps it.

## Key insight

Each move flips two cells, so the count of negative cells can only change by two. Its parity, odd or even, is fixed. An even count can all be made positive. An odd count always leaves one negative cell, and the cheapest one to leave is the cell with the smallest size anywhere in the grid.

## Questions that lead there

1. What does one move do to the number of negative cells?
2. Is there anything a move never changes?
3. If the count is even, can every cell be positive?
4. If the count is odd, what is the cost of the cell that stays negative?
5. Which cell should stay negative to make that cost as small as possible?

## Traps

- **Flipping every negative number.** Ask: "After the moves, how many cells can be negative if the count started odd?" Let them run `one-negative`.
- **Choosing the smallest negative cell.** Ask: "Must the cell left negative already be negative?" Let them run `small-positive-cell`.

## Prerequisites

- Reading a grid of rows and columns.
- Parity: whether a count is odd or even, and what adding two does to it.
- Using a 64-bit integer when a total can get large.
