## Pattern

Compare each item with a neighbour along a fixed direction, and stop at the first mismatch.

## Key insight

A diagonal holds one value exactly when each of its cells equals the cell just before it on that diagonal. Checking those neighbour pairs for every cell covers every diagonal, so there is no need to gather the diagonals.

## Questions that lead there

1. Which cells sit on the same diagonal, and how do you tell which diagonal a cell belongs to?
2. For a 2 by 3 grid, how many pairs of neighbours along a diagonal are there?
3. If two cells on a diagonal are equal, and the next two are equal, what can you say about all four?
4. Which cells have a cell before them on their diagonal? Which cells don't?
5. Why does checking only the two ends of a long diagonal leave something out?

## Traps

- **Checking only the main diagonal.** Ask what the question says about the other diagonals. Let them run `off-diagonal-clash`.
- **Checking only the ends.** Ask whether a diagonal can have equal ends and a different cell in the middle. Let them run `middle-differs`.
- **Zero as a value.** Ask whether a zero should be treated differently from other numbers. Let them run `zero-clash`.

## Prerequisites

- Two nested loops over a grid, with row and column indices.
- Reading a 2D list as rows of values.
