## Pattern

Count once, then try every choice. When there are only a few choices, count what each one needs in a single pass, and work out every choice from the counts.

## Key insight

Once the letter's value and the background's value are chosen, each group changes the cells that don't hold its value. That number comes from a count, not from reading the grid again.

## Questions that lead there

1. Show `question`. Which cells are on the letter, and which are background?
2. Suppose the letter must be all 1 and the background all 2. Which cells change?
3. How many ways are there to choose the two values? Why not nine?
4. How would you find the best choice with no cleverness? Show `mark-wrong-cells`, then step through it.
5. The grid is read again for every choice. What does one choice really need to know about the letter's cells?
6. So what could you write down in one pass? Show `count-once`, then step through it.
7. The letter has 7 cells and five of them hold 1. How many changes make it all 1?
8. How do you get the total for a pair? Show `price-pairs`, then step through it.
9. What if the same value is the most common one in both groups?

## Traps

- **Choosing each group's value on its own.** Both groups can pick the same value, and then no letter shows. Let them run `all-ones-three-by-three`.
- **Drawing an X.** The arms stop at the centre. If the two diagonals run on to the bottom row, the letter has the wrong cells. Let them run `already-written-five`.
- **Starting the stem at the top.** The stem runs from the centre down, not along the whole middle column. Let them run `already-written-five`.
- **Counting the centre twice.** Both arms and the stem reach it, but it is one cell. Ask how many cells the letter has on a grid of three rows. Let them run `all-zeros-five`.

## Prerequisites

- Reading a grid by row and column.
- The two diagonals of a square: column equal to row, and column equal to `n - 1 - row`.
- Counting how often each value appears.
