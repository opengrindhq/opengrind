## Pattern

One pass over a matrix: test each cell on its own value, and add an amount that comes from its position.

## Key insight

Whether a cell is special depends only on its own value, and what it adds depends only on its position. So one visit settles a cell. A special cell can add 0, so finding one has to be remembered apart from the total.

## Questions that lead there

1. Show `question`. Which cells are special, and what does each one add?
2. How can you get the last digit of a number, and how do you remove it?
3. Show `digits`, then step through it. Which two values are special?
4. The sum is 27 after one digit of 153. Why can't you decide yet?
5. Does one cell change the result of another? Show `walk` at its start. What does each of the two grids tell you?
6. Step once. The total is still 0. What has changed?
7. Step to the end of `walk`. Which amounts on the right make up the answer?
8. Show `none-special`, then step through it. The total is 0 here too. Why is the answer not 0?
9. Show `from-one`, then step through it. Which part of the work is still right, and which part is wrong?
10. Could any cell be skipped without reading it?

## Traps

- **Returning -1 whenever the total is 0.** Ask: "What does a special cell in row 0, column 0 add?" Let them run `single-cell-153`.
- **Returning 0 when no cell is special.** Ask: "How does your code know that it found one?" Let them run `example-2`.
- **Numbering rows and columns from 1.** Ask: "Which number does the first column have?" Let them run `row-with-153`.
- **Adding up the digits instead of their cubes.** Ask: "What is the digit cube sum of 2?" Let them run `digit-sum-trap`.
- **Adding the value of a special cell.** Ask: "Does the question add values or positions?" Let them run `example-1`.
- **Taking the digits from the value itself.** Ask: "What is left in that variable after the digit loop?" Let them run `example-1`.

## Prerequisites

- Visiting every cell of a matrix with two loops.
- Taking a number apart digit by digit, with division by 10 and its remainder.
- Keeping a true or false variable next to a total.
