## Pattern

Spread outward from all the zeros at the same time, one step per layer.

## Key insight

The distance to the nearest zero grows by one per step. If every zero starts a search at once, the first search to reach a cell has come from its nearest zero. Each cell is reached once, so the work is proportional to the grid's size.

## Questions that lead there

1. Which cells are one step away from a zero?
2. If a cell is two steps away from a zero, which neighbour is it one step from?
3. What distance should every zero start with?
4. If two zeros are both close to a cell, which one decides its answer?
5. Why does starting from every zero at once give each cell the right answer?

## Traps

- **Searching from one zero.** Ask: "What if the cell you are measuring is closer to a different zero?" Let them run `two-zeros-trap`.
- **One pass over the grid.** Ask: "Which zeros can a single pass from the top left reach a cell through?" Let them run `corner-zero-trap`.

## Prerequisites

- Queues and taking items off them in order.
- Grid neighbours and bounds.
