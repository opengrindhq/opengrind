## Pattern

A simulation that becomes a single index formula once you read the grid in one order.

## Key insight

Reading order turns the grid into one line. A shift is then just a move along that line, and moves wrap around the total cell count, not the row length.

## Questions that lead there

1. Where does the value in the last cell go after one shift?
2. If you read the grid row by row, what does a shift do to the list of values?
3. Which number do shifts wrap around: the row length, or the number of cells?
4. If k is larger than the cell count, what does that tell you about the work?
5. Once each value has a new position, how do you turn the list back into rows?

## Traps

- **Shifting rows alone.** Ask: "Where does the last value of the first row go?" Let them run `row-carry-trap`.
- **Wrapping at the row length.** Ask: "Is a shift of a 2 by 3 grid the same as a shift of one row?" Let them run `modulo-trap`.
- **Forgetting the single cell.** A one-cell grid never changes. Let them run `one-cell`.

## Prerequisites

- Two-dimensional lists and their indices.
- The modulo operator.
- Reading a grid in row order.
