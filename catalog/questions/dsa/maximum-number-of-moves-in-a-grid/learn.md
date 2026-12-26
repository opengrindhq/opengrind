## Pattern

Dynamic programming on a grid, from the last column to the first. The most steps you can make from a cell depends only on the cells it can step to.

## Key insight

The steps you can make from a cell don't depend on how you got there. So give each cell a count, the most steps you can make from it, and work it out once. It is 1 + the largest count among the strictly bigger cells in reach, or 0 if there are none.

## Questions that lead there

1. Show `question`. From a cell, which cells are in reach? Which of them can you step to?
2. Would you always step to the biggest value in reach? Show `greedy`, then step through it. What did the step to the 9 cost?
3. If no value tells you which step is best, what do you have to try?
4. Show `every-walk`, then step through it. Which cells does the second start visit again? Did anything about them change?
5. If each cell can lead to three more, what does one extra column do to the number of walks?
6. What one number would you want to know about each cell, so you never walk on from it twice?
7. Show `counts` at its start. Why are the counts of the last column all 0? Step once. Where does the 1 come from?
8. Step on to the 9. Why is its count 0 when it is the biggest value in the grid?
9. Step on to the 2. It can step to the 9 or the 3. Which count does it use, and why is that safe?
10. Once a column of counts is done, which counts do you still need?
11. Where is the answer, and why only there?

## Traps

- **Always stepping to the biggest value.** Ask: "What does the step to the biggest value cost you one column later?" Let them run `greedy-trap`.
- **Forgetting the row above.** Ask: "Which three cells are in reach from one cell?" Let them run `upward-trap`.
- **Accepting an equal value.** Ask: "The statement says strictly bigger. Is 7 bigger than 7?" Let them run `equal-tiles`.
- **Taking the largest count in the whole grid.** Ask: "Where must every walk start?" Let them run `late-climb`.
- **Keeping one list for two columns.** Ask: "When you work out a cell, is the count of the row above still the one from the next column?" Let them run `tall-column`.

## Prerequisites

- Two-dimensional lists, and staying inside their edges.
- Building one column of values from another.
- Why working out the same answer twice is wasteful.
