## Pattern

Compare sorted rows by how many ones they hold, and skip any row that cannot beat the best so far.

## Key insight

A sorted row is zeros then ones. So a row can only beat the best count if its cell at that position is a 1. Checking one cell rules a row in or out, and counting leftward only ever raises the best.

## Questions that lead there

1. Write the version that counts every row. How many cells is that for 100 by 100?
2. In a sorted row, where are the ones?
3. If the best so far has `best` ones, which cell must a row have as a 1 to beat it?
4. Once a row beats it, how far left do you need to count?
5. Why does the total work stay bounded even when many rows are checked?

## Traps

- **Ties.** Ask which row should win when two rows have the same count. Let them run `tie-later-row`.
- **Empty first row.** Ask what the first row tells you about the rows below it. Let them run `first-row-empty`.

## Prerequisites

- Arrays and nested loops over a grid.
- Why a sorted row can be read from one end.
- Keeping a best-so-far value while scanning.
