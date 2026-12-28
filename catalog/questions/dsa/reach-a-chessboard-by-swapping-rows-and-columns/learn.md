## Pattern

Find what the moves can never change, use it to shrink the board to two lines, then count the wrong places in each line.

## Key insight

Every row must be the top row or its opposite. So column swaps that make the top row alternate make every row alternate, and row swaps do the same through the left column. Each swap fixes two wrong places in its line.

## Questions that lead there

1. Show `question`. On the finished chessboard, how does each row compare with the top row?
2. Take any two rows. If you swap two columns, can rows that matched stop matching?
3. So what must already be true of the board you are given? Show `two-kinds`, then step through it.
4. What does a row's first cell tell you about the rest of the row?
5. What if one cell breaks that rule? Show `broken-row`, then step through it.
6. Suppose column swaps make the top row take turns. What happens to all the other rows? Show `one-line-fixes-all`, one stage at a time.
7. So how many lines do we have to look at, and which swaps fix which line?
8. A line has some places that are wrong. How many of them can one swap put right?
9. In how many ways can a line take turns? Show `count-wrong`, then step through it.
10. With five places, can both patterns still be reached? Show `odd-size`, then step through it.

## Traps

- **Accepting only 0 in the corner.** Ask: "Is a board with 1 in the top-left corner a chessboard?" Let them run `odd-corner-one`.
- **Reading only the two lines.** Ask: "The top row and left column look fine. What about the cells in the middle?" Let them run `flipped-middle`.
- **Taking the cheaper pattern on an odd size.** Ask: "The line has three 1s in five places. Which value must come first?" Let them run `odd-three-ones`.
- **Forgetting to halve.** Ask: "Two places are wrong. How many swaps is that?" Let them run `one-col-swap`.

## Prerequisites

- Reading a grid by row and by column.
- XOR of two bits: 1 when they differ, 0 when they match.
- Even and odd positions, using the remainder after dividing by 2.
