## Pattern

Fill a table with one number per cell, where each number is built from a few neighbours that came before it. The answer is read off the table at the end.

## Key insight

A square of ones that ends at a cell can only be as big as the smallest of the squares ending at the cell above, the cell to its left, and the cell diagonally up and left, plus one. Those three cells together limit how far the square can reach.

## Questions that lead there

1. What does the largest square look like if its bottom right corner is in a given cell?
2. Which cells must all be ones for a square of side two to end there?
3. If the square of side two fits, what does it say about the square of side one?
4. Which neighbours of a cell tell you about the square ending at that cell?
5. Why would the diagonal neighbour matter, when the other two seem to cover the same cells?
6. Can you keep only the previous row, and what does the row above need to be?

## Traps

- **Taking the longest run of ones.** Ask: "Is a run of four in one row a square of four?" Let them run `wide-strip`.
- **Leaving out the diagonal.** Ask: "What stops a square from growing over a corner that is zero?" Let them run `diagonal-trap`.

## Prerequisites

- Two dimensional arrays, and reading a grid row by row.
- Filling a table where each entry depends on earlier entries.
