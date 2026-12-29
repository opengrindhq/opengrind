You are given `grid`, a square grid of `n` rows and `n` columns, as a list of `n` strings. A cell holding `.` is empty, and a cell holding `#` is blocked. Row `0` is the top row and row `n - 1` is the bottom row.

A path starts on any empty cell of the bottom row. Each move goes one cell up or one cell right, and only onto an empty cell.

A path stops as soon as it is in the rightmost column. So a path that starts there makes no moves, and it still counts as one path.

<figure data-figure="question"></figure>

Two paths are different when they visit a different sequence of cells. Return the number of different paths, modulo `1000000007`. If there are none, return `0`.

## Constraints

- `1 <= n <= 1000`, where `n` is both the number of rows and the length of each row
- Each character is `.` or `#`
