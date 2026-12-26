## Pattern

Rotating an array, once the grid is read row by row as one line.

## Key insight

In reading order, the end of a row sits beside the start of the next. So a shift is one step along a line, and `k` shifts are one move of `k` places, wrapping round at the number of cells.

## Questions that lead there

1. Show `question`. In one shift, where does a value in the middle of a row go? The value at the end of the top row? The one in the last cell?
2. How would you do it with no cleverness at all? Show `one-shift`, then step through it.
3. After 3 shifts, as many as a row has cells, is the grid back as it was? After how many is it?
4. So with `k = 8` and 6 cells, how many shifts really count?
5. Write the values down in the order a shift moves. Show `one-line`. Where are 30 and 40 now?
6. In that line, what does one shift do to a value? What do `k` shifts do?
7. The value at place 4 must move 2 places, and the last place is 5. Where does it land? Show `new-places`, then step through it.
8. How do you turn the new line back into rows?

## Traps

- **Shifting each row alone.** Ask: "Where does the last value of the top row go?" Let them run `row-carry-trap`.
- **Wrapping at the row length.** Ask: "How many shifts does a value need to come back to its own cell?" Let them run `modulo-trap`.
- **Taking off only one full round.** Ask what happens when there have been several rounds. Let them run `one-cell`.
- **Cutting the line by the number of rows.** Each piece must be as long as a row. Let them run `one-row`.

## Prerequisites

- Grids as lists of rows, and their indices.
- The remainder operator.
