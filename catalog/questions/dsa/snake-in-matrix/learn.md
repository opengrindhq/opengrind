## Pattern

Simulation on a grid: keep the position as a row and a column, and turn it into a cell number at the end.

## Key insight

A cell's number is the count of cells before it: `n` for each full row above, plus the cells to its left. So a row and a column are enough, and the grid never has to be built.

## Questions that lead there

1. Show `question`. Follow the moves with your finger. Where does the snake stop?
2. How would you get that number in code with no cleverness at all? Show `number-grid`, then step through it.
3. How many numbers did we write, and how many did we read?
4. Show `count-before` with only the last cell marked. How many full rows are above it, and how many cells is that?
5. Which cells in its own row come before it? Now show the rest of the picture.
6. So what do you need to know about the snake to work out its number?
7. Which of the two numbers does each command change, and by how much?
8. Show `two-numbers`, then step through it. Before each step, ask which number in the card will change.
9. Could you keep only the cell number? What would a move down add to it?

## Traps

- **Swapping row and column in the last line.** Ask: "How many full rows are above the snake, and how many cells does each hold?" Let them run `right-then-down`.
- **Adding to the row for UP.** Rows count from the top, so going up makes the row smaller. Let them run `example-3`.
- **Keeping one number and adding 1 for DOWN.** Ask how many cells come between a cell and the one below it. Let them run `two-by-two-down`.
- **Counting cells from 1.** The first cell is 0, so the answer comes out one too high. Let them run `single-right`.

## Prerequisites

- Lists and a single loop over them.
- Rows and columns of a grid, counted from 0.
