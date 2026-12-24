You get `board`, a grid of cells. Each cell is live (1) or dead (0). Its neighbours are the cells touching it: above, below, left, right and on the four diagonals. A cell has up to eight. Nothing lies past the edge, so a cell there has fewer.

The next state of a cell depends on how many of its neighbours are live:

- A live cell with fewer than two live neighbours dies.
- A live cell with two or three live neighbours stays alive.
- A live cell with more than three live neighbours dies.
- A dead cell with exactly three live neighbours comes alive. Any other dead cell stays dead.

All cells change at the same moment, so every count uses the board as given.

<figure data-figure="question"></figure>

Change the board where it sits to its next state, and return nothing.

## Constraints

- The board has between 1 and 25 rows.
- Each row has between 1 and 25 cells, and all rows have the same length.
- Every cell is 0 or 1.
