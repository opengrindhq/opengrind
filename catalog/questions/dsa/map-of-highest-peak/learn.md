## Pattern

Spread outward from many sources at once, one ring at a time.

## Key insight

No land cell can be taller than its distance to the nearest water, since every step changes height by at most one. Spreading outward from all water cells together reaches every land cell at exactly that distance.

## Questions that lead there

1. Start at a water cell. How tall can a neighbour be?
2. Following that rule, how tall can a land cell possibly be, given where the water is?
3. Can you reach all the land cells in order of their distance from the water?
4. What do you need in place before the spread starts?

## Traps

- **One direction only.** Ask what happens to a cell whose water is below and to its right. Let them run `bottom-right-water`.
- **Taking the first water found.** Ask which water cell a land cell should measure to. Let them run `two-waters`.

## Prerequisites

- Breadth-first search with a queue.
- Walking the four neighbours of a grid cell and staying inside the grid.
