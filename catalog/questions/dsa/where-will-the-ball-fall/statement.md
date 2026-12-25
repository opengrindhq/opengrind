A box has `m` rows and `n` columns. Each cell holds one slanted mirror. A `1` mirror sends a ball one column to the right. A `-1` mirror sends it one column to the left.

<figure data-figure="question"></figure>

A ball lands in a cell, and the mirror there sends it sideways into the next column of the same row. If it gets through, it drops into the row below, in that new column, and the same thing happens again. A ball that gets through the last row leaves the box from the column it is in.

A ball gets stuck when either of these happens:

- its mirror would send it past a side wall of the box, or
- the mirror in the column it is sent to points the other way and would send it straight back. The two mirrors form a V.

Drop one ball into the top of each column. The balls never affect each other. Return a list `answer` of length `n`, where `answer[j]` is the column the ball dropped in column `j` leaves from, or `-1` if that ball gets stuck. Columns are numbered from 0.

## Constraints

- `1 <= m, n <= 100`
- `grid[i][j]` is `1` or `-1`.
