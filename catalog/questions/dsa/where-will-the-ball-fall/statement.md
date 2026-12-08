A box has `m` rows and `n` columns. Each cell holds one slanted mirror. A `1` mirror sends a ball one column to the right. A `-1` mirror sends it one column to the left.

A ball is dropped into the top of one column. The mirror in the cell at the top sends it sideways into the neighbouring column. From there it drops straight down into the cell below, and the same thing happens in that row. A ball that drops out of the last row has left the box.

A ball gets stuck instead when either of these happens:

- its mirror would send it past one of the side walls, or
- the cell it is sent into has a mirror that sends it straight back, so the two mirrors form a V.

Drop one ball into the top of each column. Return a list `answer` of length `n`. `answer[j]` is the column the ball dropped in column `j` leaves from at the bottom, or `-1` if that ball gets stuck.

## Constraints

- `1 <= m, n <= 100`
- `grid[i][j]` is `1` or `-1`.
