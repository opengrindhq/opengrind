You get a 9 by 9 grid called `board`. Each cell holds a digit from `1` to `9`, or a `.` for an empty cell.

Decide whether the filled cells follow these rules:

- Each row has no digit repeated.
- Each column has no digit repeated.
- Each of the nine 3 by 3 boxes has no digit repeated.

Empty cells do not count. A board can follow the rules even if it cannot be completed.

Return `true` if every rule holds, and `false` if any rule is broken.

## Constraints

- `board.length == 9`
- `board[i].length == 9`
- Each `board[i][j]` is a digit from `1` to `9`, or `.`.
