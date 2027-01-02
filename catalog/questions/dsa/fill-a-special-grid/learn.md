## Pattern

Divide and conquer: cut the square into quarters, and fill each one with the same procedure.

## Key insight

A quarter follows the same rule as the whole grid. Only its first value differs, so its corner, its side and its first value are all it needs.

## Questions that lead there

1. Show `question`. Which quarter holds the smallest values? Which one holds the largest?
2. For `n = 1` there are four cells. Which value goes in each?
3. For `n = 3`, how many values does one big quarter hold? So where does each quarter start?
4. Now cut each quarter again. What does a cell gain this time? Show `layers`, then step through it.
5. How many times did we visit each cell? Could one visit be enough?
6. Look at one quarter alone. What is the same as the whole grid, and what is different?
7. What must we tell a quarter so it can fill itself?
8. If a square starts at `base`, where does each of its quarters start? Show `quarters`, then step through it.
9. When does the cutting stop?
10. Why can't two quarters ever share a value?

## Traps

- **Swapping the last two quarters.** The top-left is the largest, not the bottom-left. Ask: "Which quarter comes third?" Let them run `n-one`.
- **Starting every square at 0.** Ask: "Does this quarter know where its values begin?" It passes `n-one`, so let them run `example-1`.
- **Taking `half` as the size of a block.** A quarter has `half` rows of `half` cells. It passes `n-one` too. Let them run `example-1`.
- **Stopping at 2 by 2 squares.** With `n = 0` the grid is one cell, so the cutting never stops. Let them run `example-2`.

## Prerequisites

- Reading and writing cells of a 2D grid by row and column.
- A function that calls itself, with a case where it stops.
