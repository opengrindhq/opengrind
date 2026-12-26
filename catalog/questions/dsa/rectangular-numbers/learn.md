## Pattern

A grid where each cell's value depends only on where it sits, so every cell can be filled on its own.

## Key insight

A cell's row and column numbers already give its steps to all four sides: `i`, `j`, `size - 1 - i` and `size - 1 - j`. The smallest is the closest side, and the cell holds n minus that count. The layers come out by themselves.

## Questions that lead there

1. For n = 3, how many rows and columns are there, and what does the outer edge hold? Show `question`.
2. Start in the middle of the top row and go down to the centre. How does the value change with each step?
3. Take the cell in row 1, column 2. How many steps is it from each side? Show `one-cell`, and ask for each count before its walk appears.
4. Which of the four counts gives the value, and why that one?
5. For n = 100, how much walking would it take to count this for every cell? What do the row and column numbers already tell you?
6. What will the middle row hold? Show `row-by-row`, then step through it, asking for each row before it is filled.
7. What grid would you get from the top and bottom alone? Let them say, then show `two-sides-only`.
8. What does a value of 10 look like once it is written as text? Show `ten-in-one-cell`.

## Traps

- **Measuring only two sides.** The layers turn into stripes. Let them run `example-1` and look at the middle row.
- **Reading a row back digit by digit.** From n = 10 on, a value can take two digits. Let them run `n-ten` and count the cells of the top row.
- **Using n as the number of rows.** The grid has 2n - 1 rows and columns, so it comes out too small. Let them run `example-1`.
- **Off by one on the far sides.** The last row is size minus 1, not size. With that slip, the bottom and right edges count as 1 step in. Let them run `n-one`, where the slip is hidden, then `example-1`, where it shows.

## Prerequisites

- Two nested loops over a grid.
- The minimum of several numbers.
