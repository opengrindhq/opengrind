## Pattern

Build a grid one row at a time, where each cell depends only on its position.

## Key insight

The outline of a rectangle is decided by position. The top and bottom rows are full. Every other row only has stars at its two ends. A breadth of 1 is the one case where the two ends are the same cell.

## Questions that lead there

1. Which rows of the rectangle are entirely outline?
2. In a middle row, which columns hold a star?
3. What happens to the middle-row rule when the breadth is 1?
4. Is the bottom row like the top row, or like the middle rows?

## Traps

- **Filling the inside.** Ask: "Is the middle row solid?" Let them run `three-by-three`.
- **Drawing the bottom row like the middle rows.** Ask: "Which rows are on the outline?" Let them run `three-by-three`.

## Prerequisites

- Loops over rows and columns.
- Building strings from characters.
- Checking edge cases such as one row or one column.
