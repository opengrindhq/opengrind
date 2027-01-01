## Pattern

A grid where each cell's value depends only on its position, so every cell can be filled on its own.

## Key insight

A cell's ring is the smallest of four counts: the cells above it, below it, to its left and to its right. Even rings hold X and odd rings hold 0.

## Questions that lead there

1. Show `question`. Which cells make the outer ring, and which cells would be the outer ring if you took that one away?
2. How could you draw the rings without walking round any corners? Show `paint-over`, then step through it.
3. Which cells in `paint-over` are painted more than once? What would you need to know to paint each cell just once?
4. Number the rings from the outside, starting at 0. Pick the cell at row 2, column 1 of `question`. Which edge is it nearest to, and which ring is it on?
5. What do `i`, `j`, `n` and `m` tell you about how many cells lie between a cell and each edge?
6. Which of those four counts is the ring, and why that one? Show `four-counts`, then step through it, asking for the ring before each step.
7. What does ring 2 hold? Show `row-by-row`, asking for each row before it is filled.
8. What goes wrong if you count only from the top and the left? Show `two-edges`, then step through it.

## Traps

- **Counting only from the top and left.** The smaller of the row and column numbers ignores two edges. Let them run `three-by-three`.
- **Using n - i for the cells below.** The last row would then have 1 below it, not 0. Let them run `example-1`, then look at its bottom row.
- **Swapping n and m.** Columns are counted with m, rows with n. Let them run `example-1`, which isn't square.
- **Only two cases, the rim and the rest.** Everything inside the rim would be 0, but the third ring is X again. Let them run `example-4`.
- **Starting with the wrong character.** Ring 0 is even and holds X. Let them run `one-by-one`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- The minimum of several numbers, and the remainder after dividing by 2.
