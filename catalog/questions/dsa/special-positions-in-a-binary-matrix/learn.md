## Pattern

Summarise each row and each column once, then answer every cell from those summaries.

## Key insight

A cell is special only when its row holds exactly one 1 and its column holds exactly one 1. Those two counts can be computed in one pass each, so no cell needs its row or column scanned again.

## Questions that lead there

1. For one cell with a 1, which other cells decide whether it is special?
2. If you know how many ones a row holds, what do you know about every cell in that row?
3. Could you find the same answer by counting, instead of scanning from each cell?
4. How many passes over the grid does counting take?
5. Does a cell need anything except its own value and two counts?

## Traps

- **Looking only at the row.** Ask what happens when another row also has a 1 in this column. Let them run `column-clash`.
- **Leaving out the last row.** Ask which rows the column counts read. Let them run `two-diagonal-ones`.
- **Forgetting the cell itself.** Ask whether a one that is alone should count on its own. Let them run `single-one`.

## Prerequisites

- Nested loops over a grid.
- Keeping a running count per row and per column.
