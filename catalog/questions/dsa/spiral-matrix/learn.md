## Pattern

Walk the grid in a fixed order, and keep just enough about what has been visited to know when to stop or turn.

## Key insight

A spiral is a series of nested outer layers. Each layer is four sides, and once a side is walked, the grid left to walk is smaller by one row or one column.

## Questions that lead there

1. If you walk the top row and then the right column, what is the next cell you need?
2. After the top row, which cells are no longer unvisited?
3. What is different about a grid with only one row, when it comes to walking the bottom?
4. Can you describe the unvisited part of the grid with just a few numbers?
5. After each side, what changes about those numbers?

## Traps

- **Walking into a cell already taken.** Ask: "What should happen when the next cell has been visited?" Let them run `turn-trap`.
- **Walking the bottom row when only one row is left.** Ask: "How many rows are left after the top row?" Let them run `single-row-trap`.
- **Forgetting the single column.** Ask what the left sweep does when there is one column. Let them run `one-column`.

## Prerequisites

- Two-dimensional arrays and their indices.
- Loops with a changing start and end.
- Reasoning about what is left after each step.
