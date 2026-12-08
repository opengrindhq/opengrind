## Turn, then let stones fall

Turn the crate first. Then sweep the whole crate, moving each stone that has an empty cell below it one step down. Stop when a sweep moves nothing. A stone can need up to `n` sweeps to reach its resting place, and each sweep touches every cell, so this is O(m n²) time and O(mn) space. It is correct. Its work grows with the square of the crate's width, so it is the approach to replace once the one-pass idea is in hand.

## Scan each row from the right

Turning clockwise makes each row of the crate a column of the new one, and the row's right-hand end becomes the floor. So a stone only ever falls toward that end. Walk each row from the right, keeping the lowest spot the next stone can reach. An obstacle stops everything above it, so it resets that spot to the cell just left of it. A stone takes the spot and moves the spot one step back.

Walk the second example, `[[".", "#", "#"], ["#", "*", "."]]`, which turns into three rows and two columns.

First row, read from the right:

| Column | Cell | Action | Spot after |
|---|---|---|---|
| 2 | `#` | stone lands on spot 2 | 1 |
| 1 | `#` | stone lands on spot 1 | 0 |
| 0 | `.` | nothing | 0 |

Second row, read from the right:

| Column | Cell | Action | Spot after |
|---|---|---|---|
| 2 | `.` | nothing | 2 |
| 1 | `*` | obstacle stays, spot resets to 0 | 0 |
| 0 | `#` | stone lands on spot 0 | -1 |

The new crate is `[["#", "."], ["*", "#"], [".", "#"]]`.

Each cell is visited once, so this is O(mn) time. The new crate is the only extra space, so O(mn) space.
