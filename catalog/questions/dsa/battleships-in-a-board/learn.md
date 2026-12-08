## Pattern

Count one representative cell per object in a grid, found in a single scan by checking only the cells that come before it.

## Key insight

A battleship runs straight, either across or down. Its first cell in reading order is the only one with no ship cell above it or to its left. Counting those cells, and only those, counts each battleship once, with no extra memory and no change to the board.

## Questions that lead there

1. If you count every ship cell, how many times is a three-cell ship counted?
2. Which neighbours of a ship cell belong to the same ship when the ship runs across? When it runs down?
3. In reading order, which cell of a ship do you meet first?
4. What must be true of the cell above and the cell to the left of that first cell?
5. Why can a battleship never be counted from two different cells?

## Traps

- **Counting only one neighbour.** Ask: "A ship that runs down a column: which of its cells has a ship cell to its left?" Let them run `pair-down`.
- **Counting only the other neighbour.** Ask: "A ship that runs across a row: which of its cells has a ship cell above it?" Let them run `pair-across`.

## Prerequisites

- Nested loops over a grid, with care at the first row and column.
- The difference between a cell and the object it belongs to.
