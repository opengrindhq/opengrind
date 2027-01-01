## Pattern

Row-by-row traversal of a grid, where the row number decides the direction.

## Key insight

Counting from 0, even rows are read left to right and odd rows right to left. Read each row in the order it must appear, and every value goes straight on the end of the list.

## Questions that lead there

1. Show `question`. Which value comes right after the 3, and why?
2. Suppose you walk every row left to right. Where would each value of the second row have to go in the list?
3. Show `inserts`, then step through it. What happens to the red cells?
4. How many values move for one backward row of 1,000 values?
5. Could you read the second row so that nothing has to move?
6. You are at row 7, counting from 0. Which way do you read it? How do you know without looking at row 6?
7. In a backward row you have read `t` cells already. Which column is next? Try `t = 0` first.
8. Show `wave`, then step through it. Where does each new row start?
9. Which column must a backward row read last? Show `one-short`, then step through it.

## Traps

- **Stopping before column 0.** A countdown that ends at column 1 loses the row's first value. Let them run `two-by-three`.
- **Turning the wrong rows around.** Counting rows from 1 while testing `i % 2 == 0` reads the first row backwards. Let them run `one-row`.
- **Using the number of rows as the width.** A square grid hides this mistake. Let them run `three-by-two`.
- **Inserting at the front of the whole list.** The row has to start after the rows already read. Let them run `two-by-two`.

## Prerequisites

- Looping over a grid with a row index and a column index.
- The remainder operator, to tell odd from even.
