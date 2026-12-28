## Pattern

Prefix sums along both diagonals of a grid. Each side of a rhombus is then one subtraction, whatever its length.

## Key insight

Every side lies on one diagonal. Its sum is the running total at its lowest cell, minus the running total just above the side on that diagonal. If each side counts only one of its two corners, going clockwise, the four sides make the border exactly.

## Questions that lead there

1. Show `question`. Which cells count for radius 0, for radius 1 and for radius 2?
2. Two sides meet at each corner. How would you share out the cells so that no corner counts twice?
3. How would you find every sum with no cleverness at all? Show `walk`, then step through it.
4. At radius 2, which cells had we already added for a smaller rhombus? How long can a side get in a 50 by 50 grid?
5. If you knew the total of a diagonal up to any cell, how would you get the sum of a stretch in the middle of it?
6. Which two directions do the sides run in? How do you get one total from the entry a row above? Show `totals`, then step through it.
7. What is the bottom side's lowest cell, and which entry lies just above the side on its diagonal? Show `falling-sides`, then step through it.
8. Which two sides are left, and where do they come from? Show `rising-sides`, then step through it.
9. The sum 23 comes up twice. How many places should it take in the answer?

## Traps

- **Counting corners twice.** Ask: "Which side does the top corner belong to?" Adding all four sides with both ends gives 48 in place of 24. Let them run `example-2`.
- **Subtracting the total at the side's highest cell.** That drops one cell of the side. Ask which entry holds only what lies above the side. Let them run `example-2`.
- **Forgetting radius 0.** A single cell is a rhombus too. In a grid with one row there is nothing else, so the answer comes out empty. Let them run `example-1`.
- **Keeping repeated sums.** Ask how many places one value may take. Let them run `uniform-square`.
- **Checking only the bottom and right edges.** In Python a negative index quietly reads from the other end of the grid, so a rhombus that doesn't fit still gets a sum. Let them run `two-by-three-no-ring`.

## Prerequisites

- Walking a grid by row and column.
- Running totals of a list, and getting the sum of a stretch from two of them.
- A set, which keeps each value once.
