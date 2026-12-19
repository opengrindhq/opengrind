## Pattern

Search a grid from many starting cells at once. Here, two floods climb uphill from each ocean's edge, and the answer is the cells both reach.

## Key insight

Rain runs down from a cell to the sea, so climbing up from the sea finds every cell that drains there. One climb per ocean replaces one search per cell.

## Questions that lead there

1. Which edges does each ocean touch, and which cells touch both? Put up `question`.
2. Pick the 3 at row 1, column 0. Where can its rain go? Is following the lowest neighbour enough? Put up `every-cell` and step to that cell.
3. Checking every cell this way is correct. How much work does it do, and what work does it repeat?
4. Rain runs from a cell to a neighbour that is not higher. Read backwards, from the sea, which way does that step go?
5. How would you find every cell that drains to the Pacific with one search? Put up `flood` and step through the Pacific flood. Before each step, ask which neighbours will join.
6. Can rain cross between two cells of the same height? Stop on the step where the 2 at row 1, column 1 joins.
7. Once both floods are done, which cells are the answer? Step to the end of `flood`.
8. How many times can one cell go on a flood's stack?

## Traps

- **Following the lowest neighbour.** Ask: "Does rain take only one way down?" Let them run `lowest-step-trap`.
- **Climbing only to higher cells.** Ask: "Can rain cross flat ground?" Let them run `equal-step-trap`.

## Prerequisites

- Walking a grid's side neighbours and checking that a cell is inside the grid.
- A search with a stack and a record of cells already reached.
