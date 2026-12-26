## Pattern

Dynamic programming on a grid, one column at a time. Each cell's best total depends only on the cells in the column before it.

## Key insight

The most gold on a path to a cell is the cell's own gold plus the largest total among the cells that can move into it. Every path into the cell adds that same gold, so a smaller total can never win.

## Questions that lead there

1. Show `question`. From a cell, which cells can the miner step to? What about a cell in the top or bottom row?
2. Would you start at the richest cell of the first column and always step to the richest cell in reach? Show `greedy`, then step through it. What did the first step not know?
3. If no step is safe to pick by its gold, what do you have to try?
4. Show `every-path`, then step through it. What does the number in each box mean? Which cells are worked out in both trees, and do their answers change?
5. With 100 columns, about how many paths does one starting cell have?
6. What one number would you want to know about each cell, so you never work it out again?
7. Show `totals` at its start. Why is the first column just a copy? Step once. Which totals can lead to this cell?
8. Why can we forget the smaller totals? Step through the rest.
9. Once a column of totals is done, which earlier columns do you still need?
10. Where is the answer, and why there?

## Traps

- **Stepping to the richest cell in reach.** Ask: "What does the column after that cell hold?" Let them run `greedy-trap`.
- **Only moving straight right.** Ask: "Which cells can move into this one?" Let them run `one-step-trap`.
- **Starting in the top row only.** Ask: "Which rows may the miner start in?" Let them run `one-column-tall`.
- **Reading past the edge of the mine.** Ask: "A cell in the top row has no row above it. What does your code read there?" Let them run `tall-narrow`.
- **Writing the new totals over the ones still being read.** Ask: "When you fill the second row, is the total above it still the old one?" Let them run `example-1`.

## Prerequisites

- Two-dimensional lists, and indexing them safely at the edges.
- Recursion, and why working out the same answer twice is wasteful.
- Building one column of values from another.
