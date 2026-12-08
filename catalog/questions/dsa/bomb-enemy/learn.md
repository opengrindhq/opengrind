## Pattern

Many queries that look at the same stretch of a grid, split by walls, so each stretch is counted once and reused.

## Key insight

Walls split each row and column into stretches. Every empty cell in one stretch sees the same enemies in that direction. Count the stretch once and give every cell its count. Then one bomb is just two lookups added together.

## Questions that lead there

1. Write the brute force out loud. For a 500 by 500 grid of empty cells, how many steps does one bomb take?
2. Two empty cells in the same row, with no wall between them, see which enemies to the left?
3. What does a wall change about which enemies a blast reaches?
4. How many directions does one bomb need, and can you add the results for each direction separately?
5. Which values can you compute ahead of time, and then reuse for every cell?

## Traps

- **Ignoring the walls.** Ask what happens to the blast when it meets a wall. Let them run `wall-blocks`.
- **Reusing a count across a wall.** Ask what changes when the scan passes a wall. Let them run `wall-blocks`.

## Prerequisites

- Two-dimensional lists, and scanning rows and columns.
- Precomputing a value once and reusing it, such as a running count.
