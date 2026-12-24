## Pattern

Work out a value once for a whole stretch of a grid, store it in every cell, then answer each cell by looking it up.

## Key insight

Walls cut each row and each column into stretches. Every cell in a stretch has the same blast in that direction. So count each stretch once, and a bomb's kills are its row count plus its column count.

## Questions that lead there

1. Show `question`. Where would you put the bomb, and which enemies would it kill?
2. How would you find the best cell with no cleverness at all? Show `each-bomb`, then step through it.
3. On an open 500 by 500 grid, how many cells does one bomb walk over? And all the bombs together?
4. Compare the two bombs in the bottom row of `each-bomb`. What did each of them find along that row?
5. So which cells of a row share the same row blast? What ends that group?
6. How often do you need to count that group? Show `row-stretches`, then step through it.
7. What has to happen to the count when you meet a wall?
8. What changes for the blast up and down? Show `column-stretches`.
9. With both grids full, how do you get the kills of one bomb? Show `add-two`, then step through it.
10. Could an enemy be counted twice in that sum?

## Traps

- **Ignoring the walls.** Ask what happens to the blast when it meets a wall. Let them run `wall-blocks`.
- **Not starting the count again after a wall.** Ask which enemies the next stretch can reach. Let them run `wall-blocks`.
- **Stopping the blast at an enemy.** Ask what the statement says stops it. Let them run `edge-line`.
- **Counting only one way.** A count that grows along the scan misses the enemies still ahead of the bomb. Let them run `column-line`.
- **Adding the counts on an enemy cell.** The enemy would count itself twice, and no bomb can go there. Let them run `no-empty`.

## Prerequisites

- Reading and writing a grid by row and column.
- Working out a value once and storing it for later.
