## Pattern

A matrix in which every row is sorted, and the question asks for a boundary that moves from row to row. The boundary of each row is one column, and the answer is the leftmost of those boundaries.

## Key insight

Look at a cell that tells you the most. The top right cell decides whether the answer is at or left of its column, and a zero there rules out the whole row for every column to its right.

## Questions that lead there

- In a sorted row, what does one cell tell you about the cells to its left and to its right?
- Which cell in the matrix can rule out a row or a column with one call?
- When you find a one, what does that say about the columns you have not checked yet?
- How many calls does a path through the matrix need, and how does that compare with checking every cell?

## Traps

- `zero-row-above`: a search that stops at the top row misses a one that sits lower down and further left.
- `staircase-tail`: a walk that returns the first one it finds misses a further left one in a later row.
- `all-zeros-wide`: a method that never reports -1 for a matrix with no one returns a column that does not exist.

## Prerequisites

Binary search on a sorted array, matrices as grids of rows and columns, and counting the calls a walk makes.
