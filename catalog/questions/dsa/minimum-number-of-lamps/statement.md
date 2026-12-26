A row of cells is given as a string `s`. Each character is `.` for a free cell or `*` for a lamp. Cells are numbered by position, from 0.

<figure data-figure="question"></figure>

A lamp lights its own cell and the cell on each side of it. A lamp at either end of the row has only one cell beside it.

You may add extra lamps, but only on free cells. The given lamps stay where they are.

Return the fewest extra lamps needed so that every cell in the row is lit. If every cell is lit already, return `0`.

## Constraints

- `1 <= s.length <= 50000`
- `s` contains only the characters `.` and `*`
