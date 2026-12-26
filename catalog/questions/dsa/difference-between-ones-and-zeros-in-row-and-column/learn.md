## Pattern

Precompute something shared. Count each row and each column once, keep the counts, then build every cell's answer from the two it needs.

## Key insight

All cells of a row share the same count of ones, and so do all cells of a column. So each line is counted once. A line's part is its ones minus its zeros, and a cell's score is its row's part plus its column's part.

## Questions that lead there

1. Show `question`. Which four numbers make the green cell's score, and which line does each come from?
2. How would you score one cell with no cleverness at all? Show `recount`, then step through it.
3. Look at the finished grids of counts in that picture. Which counts were made more than once?
4. What is the least you need to keep for a row, so that no cell counts it again?
5. Do you need a second count for the zeros? What do you already know about the line?
6. How can one pass over the grid make the counts for rows and columns together? Show `count-once` and step through it.
7. With the counts kept, how much does one cell have to read? Show `combine` and step through it.
8. As the cell moves along one row in that picture, what stays the same and what changes?
9. How many cells does a row have, and how many does a column have? Show `wrong-length` and step through it.

## Traps

- **Using one length for both lines.** Ask: "How many cells are in one row, and how many in one column?" Let them run `wide-grid-trap`.
- **Counting again for every cell.** Ask: "How often do you count the same row?" Let them run `max-wide-row` and watch it run out of time.
- **Leaving the cell out of its own lines.** Ask: "Does a cell sit in its own row?" Let them run `one-cell-one`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Counting the ones in a list by adding its values.
