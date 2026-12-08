A square grid has `n` rows and `n` columns. Each cell is either empty, written `.`, or blocked, written `#`. Row `0` is the top row and row `n - 1` is the bottom row. The input is `grid`, a list of `n` strings, one per row.

A path starts on any empty cell of the bottom row. Each move goes one cell up or one cell right, and every cell the path visits must be empty. The path stops as soon as it reaches the rightmost column. A path that starts in the rightmost column makes no moves and still counts as one path.

Two paths are different when they visit a different sequence of cells.

Return the number of paths, taken modulo `1000000007`, because the count can be very large.

## Constraints

- `1 <= n <= 1000`, where `n` is the number of rows, and every row has `n` characters
- Each character is `.` or `#`
