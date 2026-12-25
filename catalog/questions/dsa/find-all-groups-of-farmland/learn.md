## Pattern

One scan of a grid that finds each shape at a single cell, by checking only the neighbours the scan has already passed.

## Key insight

Every group is a solid rectangle, so its first cell, at the top left, and its last cell, at the bottom right, describe all of it. A farmland cell with no farmland above it and none to its left is a first cell. Every other cell has a cell of its own group in one of those two places. From the first cell, one walk down gives the last row and one walk right gives the last column. Nothing has to be remembered but the answer.

## Questions that lead there

1. Show `question`. How many groups are there, and which four numbers describe each one?
2. If you report a group at every farmland cell, how many times is the square group reported?
3. How could you remember that a group was already reported? Show `flood`, then step through it.
4. What does the second grid cost on land of 300 rows and 300 columns?
5. Every group is a solid rectangle. How many of its cells do you need to know to describe it?
6. The scan is on a farmland cell. Is looking above it enough to know that its group starts there? Show `up-only`, then step through it.
7. Which other neighbour has to be checked? Show `first-cells`, then step through it.
8. Why does every other cell of a group fail one of the two checks, and the first cell never?
9. You are on the first cell. How do you find the last row and the last column without visiting the whole group? Show `walk`, then step through it.
10. Could one diagonal walk do both jobs? Show `diagonal`, then step through it.
11. What do you do in the top row and the first column?

## Traps

- **Checking only the cell above.** Ask: "A cell in the top row of a wide group has nothing above it. Is it always the first cell?" Let them run `wide-block-trap`.
- **Walking the diagonal to the last cell.** Ask: "Where does a diagonal walk stop in a group two rows high and three columns wide?" Let them run `full-grid`.
- **Reading past the edge of the grid.** In Python, `land[-1]` is the last row, so a first cell in the top row can be missed. Let them run `single-hectare`.
- **Joining groups that meet at a corner.** A flood fill that also steps diagonally makes one group out of two. Let them run `diagonal-pair`.

## Prerequisites

- Nested loops over a grid, with care at the first row and column.
- What it means for two cells to share a side, and to meet only at a corner.
- For the first approach only: visiting joined cells with a stack.
