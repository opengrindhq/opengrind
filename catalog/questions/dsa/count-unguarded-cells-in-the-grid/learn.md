## Pattern

Work from the sources of visibility outward, stop each line at the first obstacle, and count what never gets reached.

## Key insight

A guard covers the empty cells between itself and the nearest wall or guard in each direction. In one direction, the stretches of guards that share a line never overlap. So if every guard walks its four lines once, each cell gets walked only a few times, and the total work is about the size of the grid.

## Questions that lead there

1. How many cells are there at most? How many would checking each empty cell against each guard touch?
2. For one empty cell, what is the first thing that stops a guard's view along a row?
3. If two guards sit on the same row, what does each one's view look like?
4. Can a cell be walked by two different guards in the same direction? Think about which guard is the nearest one behind it.
5. So what is the total number of steps across all guards?

## Traps

- **Looking through walls.** Ask: "A wall sits between a guard and the cell past it. Can the guard see past the wall?" Let them run `wall-trap`.
- **Checking only one axis.** Ask: "Does a guard only look left and right?" Let them run `vertical-trap`.
- **Stopping at a cell that is already marked.** Ask: "A guard looking down a column has marked a cell. Does a guard looking along that row have to stop there?" Let them run `marked-stop-trap`.

## Prerequisites

- Two-dimensional arrays and their indices.
- Walking in a straight line until a stop condition.
- Estimating the work an algorithm does by counting how often each cell is touched.
