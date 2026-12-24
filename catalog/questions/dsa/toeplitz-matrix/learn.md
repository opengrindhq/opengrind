## Pattern

One pass over a grid, comparing each cell with a neighbour in a fixed direction and stopping at the first mismatch.

## Key insight

A diagonal holds one value exactly when each of its cells equals the cell just before it, one up and one left. Checking those pairs covers every diagonal, so there is no need to collect any of them.

## Questions that lead there

1. Show `question`. Which cells sit on the same diagonal, and which cells are alone on theirs?
2. When you step one cell along a diagonal, what happens to the row and to the column? What stays the same?
3. How would you check every diagonal with no cleverness at all? Show `every-pair`, then step through it.
4. On a diagonal of three cells, the first equals the second and the second equals the third. Is there anything left to compare?
5. So which one cell does each cell need to be compared with? Where is it in the grid?
6. Which cells have nothing before them? Show `walk` at its start, then step through it.
7. What should happen at the first pair that differs? Show `clash`.
8. Why isn't it enough to compare the two ends of each diagonal? Show `two-ends`.

## Traps

- **Checking only the main diagonal.** Ask what the question says about the other diagonals. Let them run `off-diagonal-clash`.
- **Checking only the two ends.** Ask whether equal ends can have a different value between them. Let them run `middle-differs`.
- **Starting the loops at 0.** Ask which cell comes before the top-left one. In Python, index -1 reads the far end of the grid and gives no error. Let them run `example-1`.
- **Comparing with the cell above, or the one to the left.** Ask which way the diagonal runs. Let them run `example-1`.
- **Treating 0 as an empty cell.** A test such as "if the cell before has a value" skips zeros. Let them run `zero-clash`.

## Prerequisites

- Two nested loops over a grid, with row and column indices.
- Reading a cell of a grid by its row and column.
