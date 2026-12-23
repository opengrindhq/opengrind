You get a 9 by 9 grid called `board`. Each cell holds a digit from `1` to `9`, or a `.` for an empty cell.

The board is split into nine boxes of 3 by 3 cells, shaded in turn in the picture.

<figure data-figure="question"></figure>

The board is valid when:

- No digit repeats within a row.
- No digit repeats within a column.
- No digit repeats within a box.

Return `true` if the board is valid, and `false` if any rule is broken.

Empty cells never break a rule. A valid board may be one that can't be completed.

## Constraints

- `board.length == 9`
- `board[i].length == 9`
- Each `board[i][j]` is a digit from `1` to `9`, or `.`.
