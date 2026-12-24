You are given the board of a minesweeper game as a grid of characters, and the cell the player clicked. Apply the click by the rules below, then return the board.

Each cell holds one of these values:

- `M`: an unrevealed mine.
- `E`: an unrevealed empty cell.
- `B`: a revealed empty cell with no mines touching it, called a blank.
- `1` to `8`: a revealed empty cell showing how many mines touch it.
- `X`: a mine the player clicked.

A cell touches every cell next to it, corners included: eight cells, or fewer at the edge of the board.

<figure data-figure="question"></figure>

When the player clicks:

- A mine becomes `X`. Nothing else changes.
- An empty cell with at least one mine touching it becomes the digit for that count. Nothing else changes.
- An empty cell with no mines touching it becomes `B`. Then every `E` touching it is revealed by these same rules, and so on from each new blank.

Every cell the click does not reach keeps its value.

## Constraints

- `1 <= m, n <= 50`, where `m` is the number of rows and `n` the number of columns.
- Each cell of the given board is `M`, `E`, `B` or a digit from `1` to `8`.
- `click` has two numbers, the row and the column of the clicked cell, with `0 <= row < m` and `0 <= column < n`.
- The clicked cell is `M` or `E`.
