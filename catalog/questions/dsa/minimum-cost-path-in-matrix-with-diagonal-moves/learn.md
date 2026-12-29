## Pattern

Dynamic programming on a grid, one column at a time. The cheapest cost to reach a cell depends only on the cells in the column before it.

## Key insight

The cheapest cost to reach a cell is its own cost plus the smallest cost among the cells that can move into it. Every path into the cell pays that same cost next, so a costlier way in can never win.

## Questions that lead there

1. Show `question`. From the start, which cells can you move to? What about from a cell in the middle row?
2. Would you always step to the cheapest cell in reach? Show `cheapest-next`, then step through it. What did the first step not know?
3. If no move is safe to pick by its cost, what do you have to try?
4. Show `every-path`, then step through it. What does the number in each box mean? Why do some boxes hold infinity?
5. Which cells are worked out twice, and do their answers change? With 100 columns, about how many paths are there?
6. What one number would you want to know about each cell, so you never work it out again?
7. Show `costs` at its start. Why do two cells of the first column hold infinity, not zero? Step once. Why does this cell stay at infinity?
8. Step on. Which cells can move into the purple one? Why can we forget the costlier ways in?
9. Once a column of costs is done, which earlier columns do you still need?
10. Which cell holds the answer? Why not the smallest cost in the last column?

## Traps

- **Stepping to the cheapest cell in reach.** Ask: "What do the columns after that cell hold?" Let them run `example-4`.
- **Forgetting the down-right move.** Ask: "Which cells can move into the end?" Let them run `down-right-trap`.
- **Using zero for cells that can't be reached.** Ask: "What does a path pay if it begins in the top row?" Let them run `all-equal`.
- **Beginning in any row of the first column.** Ask: "Which cell does the statement say you start in?" Let them run `example-1`.
- **Taking the smallest cost in the last column.** Ask: "Did that path reach the bottom-right cell?" Let them run `two-by-two`.
- **Writing the new costs over the ones still being read.** Ask: "When you fill the second row, is the cost above it still the old one?" Let them run `up-then-down`.

## Prerequisites

- Two-dimensional lists, and indexing them safely at the edges.
- Recursion, and why working out the same answer twice is wasteful.
- Using infinity as the starting value when looking for a smallest one.
