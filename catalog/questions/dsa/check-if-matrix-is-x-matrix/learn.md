## Pattern

Scan a grid once, and use each cell's row and column numbers to decide which rule it must follow.

## Key insight

A cell is on the first diagonal when its row and column numbers are equal. It is on the second when they add up to `n - 1`. So each cell can be judged on its own, with no second grid.

## Questions that lead there

1. Show `question`. Which cells must be non-zero, and what must all the others hold?
2. Suppose you drew the X yourself on a second grid. Which two columns would you mark in row `i`? Show `mark`, then step through it.
3. How do you use the marks to check the input? Show `compare`, then step through it.
4. Both diagonals of that grid are full. Why is the answer still false?
5. How much extra space does the second grid take for 100 rows?
6. Walk down the first diagonal. What do the row and column numbers have in common?
7. Walk down the second. One number grows and the other shrinks. What stays the same?
8. Do you still need the second grid? Show `walk`, then step through it.
9. Which rule does the middle cell follow when it is on both diagonals?
10. When can you stop early? Which cell of `example-3` settles it?
11. Could you check the diagonals in the top half only? Show `top-half`, then step through it.

## Traps

- **Getting the second diagonal's sum one too big.** Ask: "In a 3 by 3 grid, what do the row and column of the top right corner add up to?" Let them run `x-of-ones`.
- **Forgetting the second diagonal must be non-zero too.** Ask: "How many diagonals does an X have?" Let them run `example-3`.
- **Checking the diagonals and nothing else.** Ask: "What must a cell off both diagonals hold?" Let them run `stray-in-last-row`.
- **Trusting the bottom half to match the top.** Ask: "Does anything force the bottom right corner to be non-zero?" Let them run `missing-bottom-corner`.

## Prerequisites

- Reading a grid by row and column numbers that start at 0.
- A loop inside a loop, and returning early from both.
