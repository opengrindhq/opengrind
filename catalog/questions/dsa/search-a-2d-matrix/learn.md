## Pattern

A grid whose rows follow one another in order is one sorted list in disguise. Search it as a list, using positions.

## Key insight

Reading the cells row by row gives one sorted sequence. A single position can be turned into a row and a column, so the list never has to be built.

## Questions that lead there

1. If you read the cells row by row, what do you get? Is it sorted?
2. How many cells are there, and what is a good first position to look at?
3. When the cell at that position is too small, which part of the list can still hold the target?
4. How do you turn one position number back into a row and a column?
5. When does the search stop?

## Traps

- **Looking only at row starts.** Ask where the target can sit. Let them run `middle-of-row`.
- **Skipping a row's last value.** Ask what the comparison does when the target equals the end of a row. Let them run `trap-row-end`.

## Prerequisites

- Binary search over a sorted array.
- Integer division and remainder, and how they map a position to a row and column.
