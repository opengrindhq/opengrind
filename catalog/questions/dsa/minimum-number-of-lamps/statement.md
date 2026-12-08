A row of cells is given as a string `s`. Each character is either `.` for a free cell or `*` for a lamp.

A lamp lights its own cell and the cell on each side of it. A lamp at either end of the row lights only the one neighbour it has.

Every cell can always be lit, because a free cell can take a lamp of its own. You may add extra lamps, but only on free cells. Existing lamps stay where they are.

Return the fewest extra lamps needed so that every cell in the row is lit.

## Constraints

- `1 <= s.length <= 50000`
- `s` contains only the characters `.` and `*`
