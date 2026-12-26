## Pattern

A staircase walk from the top-right corner: go left on a one, down on a zero, and never go back right.

## Key insight

In each row the ones sit together at the right end. So a row beats the best so far only if one particular cell is a 1: the one just left of the best row's ones, in this row. One look at it settles whether the row can win.

## Questions that lead there

1. Show `question`. Which row wins here, and why not the last one?
2. How would you find it with no cleverness at all? Show `every-cell`, then step through it.
3. How many cells does that read for 100 rows of 100 columns?
4. Where in a row are its ones? If you read a 0, what do you know about the cells to its left?
5. The best so far has two ones. How many does the next row need to win, and which single cell tells you?
6. That cell is 0. Do you need to read anything else in the row?
7. That cell is 1. What do you know already, and what is left to find out?
8. Show `walk`, then step through it. Before each step, ask which cell will be read next.
9. The best row is all ones. Which cell would you check in the next row?
10. How many ones can the walk read in total? How many zeros?

## Traps

- **Letting a later row win a tie.** Ask which row should win when two have the same count. Let them run `tie-later-row`.
- **Giving up when the first row has no ones.** Ask what the first row says about the rows below it. Let them run `first-row-empty`.
- **Reading past the left end.** Once a row is all ones, there is no cell left to check. Ask which column the code would read next. Let them run `every-row-same`.
- **Starting the best row at 0.** With no ones in the grid, nothing ever replaces it. Let them run `all-zeros-grid`.

## Prerequisites

- Reading a grid by row and column.
- Keeping the best value seen so far in one pass.
- Finding a cell by counting from the right end of a row.
