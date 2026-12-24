## Pattern

Visit every cell of a grid, and let each land cell add its own part of the answer by looking at its four neighbours.

## Key insight

A side is on the outline exactly when there is land on one side of it and water on the other. So each land cell can count its own open sides, those with water or the end of the grid beyond them. The sum is the perimeter, and nobody has to follow the outline.

## Questions that lead there

1. Show `question`. What would you have to do to follow the outline around this island?
2. How many sides does one land cell have? What is the perimeter of an island of one cell?
3. Put a second land cell beside it. What happens to the side between them?
4. So how could you get the perimeter from the number of land cells and the number of touching pairs? Show `every-pair`, then step through it.
5. Which of those checks found nothing? How far away can a touching cell be?
6. Then what is all you need to look at for one land cell?
7. What if the cell is at the end of the grid, with no neighbour on that side? Show `open-sides`, then step through it.
8. Could any side of the outline be counted twice, or missed?

## Traps

- **Counting four sides for every land cell.** Ask: "What is on the other side of a side that two land cells share?" Let them run `touch-trap`.
- **Leaving out the end of the grid.** Ask: "What is beyond the last column?" Let them run `edge-trap`.
- **Reading the neighbour before checking it is inside.** In Python, index -1 reads the last row or column. Ask what `grid[-1]` returns, then let them run `lone-cell`.
- **Taking away one side for each touching pair.** Ask how many times the shared side was counted. Let them run `touch-trap`.

## Prerequisites

- Going through a grid row by row.
- Checking that a row and column are inside the grid before reading them.
