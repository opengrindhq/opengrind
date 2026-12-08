## Pattern

Fill a grid one cell at a time with a formula, where each cell's value depends only on where it sits.

## Key insight

Each cell holds N minus its steps to the closest side. Count those steps from all four sides and take the smallest. The grid is layers rather than rows, so one formula covers every cell.

## Questions that lead there

1. For N = 2, which cells hold 2, and which one holds 1? Why that one?
2. Does a cell's value change as you move along its row? Should it?
3. In a 9 by 9 grid, which side is closest to the cell in row 4, column 0?
4. Which cells are on the outside edge, and what do they all share?
5. How many layers are there for N, counting the centre?
6. Can one formula give every cell its value without looking at its neighbours?

## Traps

- **Two-digit values.** Ask: "What does a value of 10 look like once it is written out as text?" Let them run `n-ten`.
- **Side length.** Ask: "What is the side of the square when N is 7?" Let them run `n-seven`.
- **Centre value.** Ask: "What is the centre's count of steps, and what does N minus it give?" Let them run `n-one`.

## Prerequisites

- Two nested loops over a grid.
- Working a formula out from a small example by hand.
