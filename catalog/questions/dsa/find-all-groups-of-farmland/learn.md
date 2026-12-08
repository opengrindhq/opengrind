## Pattern

A single scan of a grid, where each shape is recognised by its first cell.

## Key insight

Because every group is a solid rectangle, a farmland cell with no farmland above it and none to its left must be the top-left cell of its group. Any other cell of a group has a group cell above it or to its left. Once you have that corner, walking down its column and then along its row gives the bottom-right corner. Each cell is walked over only by the group it belongs to.

## Questions that lead there

1. Take one farmland cell in the middle of a group. Which of its neighbours belong to the same group?
2. Why can a cell with farmland above it never start a new group?
3. A cell with no farmland above it, but farmland to its left, is in a group that started earlier. Why?
4. From a corner, how do you find the bottom edge of the group? The right edge?
5. Is a cell touching another group only at a corner a problem for this rule?
6. How many times can each cell be visited in total?

## Traps

- **Checking only the cell above.** Ask: "A cell two columns into a wide block has nothing above it. Is it a new group?" Let them run `wide-block-trap`.
- **Walking the diagonal to the far corner.** Ask: "Where does a diagonal walk stop in a block two rows high and three columns wide?" Let them run `full-grid`.

## Prerequisites

- Two nested loops over a grid, with row and column bounds.
- Neighbours in four directions, and what it means for two cells to touch.
- Why a rule that holds for every cell of a rectangle can pick out exactly one cell per rectangle.
