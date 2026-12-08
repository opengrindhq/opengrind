You are given the board of a minesweeper game as a grid of characters, and the cell the player clicked. Apply the click the way the game does, then return the board.

Each cell holds one of these values:

- `M`: an unrevealed mine.
- `E`: an unrevealed empty cell.
- `B`: a revealed empty cell with no mines touching it.
- `1` to `8`: a revealed empty cell showing how many mines touch it.
- `X`: a revealed mine.

A cell touches the up to eight cells around it, diagonals included.

When the player clicks a cell:

- A mine becomes `X`. Nothing else changes.
- An empty cell with at least one mine touching it becomes the digit for that count. Nothing else changes.
- An empty cell with no mines touching it becomes `B`. Every unrevealed empty cell touching it is then revealed in the same way, and this repeats for each new blank cell.

Every cell the click does not reach keeps its value. Return the board after the click.

## Constraints

- `1 <= m, n <= 50`, where `m` is the number of rows and `n` the number of columns.
- Each cell is `M`, `E`, `B`, or a digit from `1` to `8`.
- `click` has two numbers, the row and the column of the clicked cell, with `0 <= row < m` and `0 <= column < n`.
- The clicked cell is `M` or `E`.
