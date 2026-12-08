## Pattern

A grid where each cell's value depends only on its position, so every cell can be filled on its own.

## Key insight

The value of a cell is set by the smaller of two numbers: how far its row is from the middle, and how far its column is from the middle. Cells that share that smaller number get the same value. The middle row and column hold 1, and values grow toward the corners.

## Questions that lead there

1. How many rows and columns does the grid have for a given n, and where is its middle?
2. Pick a corner. How far is it from the middle row, and from the middle column?
3. Pick the cell just above the middle. Does its column distance matter as much as its row distance?
4. Which of the two distances decides how many squares out from the centre a cell sits?
5. So what is the value of a cell in terms of those two distances?

## Traps

- **Forgetting the plus one.** The centre should hold 1, not 0. Let them run `single-cell`.
- **Taking the larger distance.** Ask which distance decides the value of a cell. Let them run `n-four`.
- **Measuring from the outside edge.** Ask where the value 1 belongs. Let them run `n-five`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Absolute values and the minimum of two numbers.
