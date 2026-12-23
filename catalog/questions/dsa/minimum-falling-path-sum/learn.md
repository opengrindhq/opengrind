## Pattern

Dynamic programming on a grid, one row at a time. Each cell's best total depends only on the cells just above it.

## Key insight

The smallest sum of a path into a cell is the cell's value plus the smallest sum among the cells above that can step to it. Every path into the cell adds that same value, so a larger sum above can never win.

## Questions that lead there

1. Show `question`. From a cell, which cells can the path step to? What about a cell at the edge?
2. Would you start at the smallest top cell and always step to the smallest cell in reach? Show `greedy`, then step through it. What did the first step not know?
3. If no step is safe to pick by its value, what do you have to try?
4. Show `every-path`, then step through it. What does the number in each box mean? Which cells are worked out in both trees, and do their answers change?
5. With 100 rows, about how many paths is that?
6. What one number would you want to know about each cell, so you never work it out again?
7. Show `sums` at its start. Why is the first row just a copy? Step once. Which sums above can lead to this cell?
8. Why can we forget the larger sums above? Step through the rest.
9. Once a row of sums is done, which earlier rows do you still need?
10. Where is the answer, and why there?

## Traps

- **Stepping to the smallest cell in reach.** Ask: "What do the rows below that cell cost?" Let them run `greedy-trap`.
- **Forgetting the diagonal steps.** Ask: "Which cells above can step to this one?" Let them run `diagonal-trap`.
- **Reading past the edge of the grid.** Ask: "A cell in the left column has no cell up and to the left. What does your code read there?" Let them run `edge-wrap-trap`.
- **Writing the new row over the sums it still reads.** Ask: "When you fill the second cell, is the sum up and to its left still the old one?" Let them run `all-negative`.
- **Taking the smallest value of the first row.** Ask: "Where does every path end?" Let them run `rising-rows`.

## Prerequisites

- Two-dimensional lists, and indexing them safely at the edges.
- Recursion, and why working out the same answer twice is wasteful.
- Building one row of values from another.
