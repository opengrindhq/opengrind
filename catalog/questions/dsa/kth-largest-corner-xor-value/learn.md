## Pattern

2D prefix XOR: work out the XOR from the top-left corner to every cell, each from its neighbours, then pick the kth largest.

## Key insight

The rectangle above a cell and the rectangle to its left cover everything but the cell itself. The block they share is counted twice, and XOR cancels it. That block's own corner value sits diagonally up and left, so one more XOR puts it back.

## Questions that lead there

1. Show `question`. Which numbers go into the corner value of the cell at row 1, column 1?
2. What is the plainest way to get every corner value? About how many cells would that read in a 1000 by 1000 grid?
3. You are at some cell, and every corner value before it is known. Which two of them cover almost all of its rectangle?
4. Take a number, XOR in 5, then XOR in 5 again. What do you have?
5. Show `counted`, then step through it. Which cells are counted twice after the second piece, and what happens to them?
6. Which corner value you already know covers exactly those cells?
7. Show `filled`, then step through it. Before each step, ask for the blue, orange and pink values and the result.
8. What goes wrong if the shared block is left out? Show `without-shared`, then step through it.
9. What should a cell on the top row use for the value above it? Why is 0 safe there?
10. Show `ranked`, then step through it. Why does the list keep both equal values?
11. What costs more, filling the table or sorting the list?

## Traps

- **Leaving out the shared block.** Ask why the first three values of a 2 by 2 grid still come out right. Let them run `two-by-two-trap`.
- **Adding instead of XOR.** Ask what 1 plus 4 plus 6 is, and what 1 ^ 4 ^ 6 is. Let them run `one-row-four-cols`.
- **Reading the wrong end.** After a sort from smallest to largest, ask where the largest value sits. Let them run `two-rows-three-cols`.
- **Dropping equal values.** Ask how many places the ranking has when the grid has six cells. Let them run `three-rows-two-cols`.

## Prerequisites

- What XOR does to two numbers, digit by digit in binary.
- Walking a grid with two nested loops.
- Sorting a list from largest to smallest.
