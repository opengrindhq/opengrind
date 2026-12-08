## Pattern

A shape check done with lengths instead of angles. Measure the distances between every pair of points, then test the pattern they must form.

## Key insight

Four sides of one length and two diagonals of a longer length, with the diagonal's squared length exactly twice the side's, pin the shape down to a square. Working with squared lengths keeps all the numbers whole.

## Questions that lead there

- How many distances are there between four points, and which ones are the sides?
- What is the relation between the two diagonals and a side of a square?
- What do you lose if you check the sides but not the diagonals?

## Traps

- Checking the four sides but not the diagonals, which lets a rhombus through: `rhombus-trap`.
- Accepting four points that all sit on one spot, because their distances are all zero: `all-same-point`.

## Prerequisites

- Distance between two points
- Sorting a short list
- Why squared lengths avoid square roots
