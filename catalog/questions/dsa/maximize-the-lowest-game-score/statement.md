A row has `n` cells numbered `0` to `n - 1`. Every cell starts with a score of 0.

A player starts just before cell `0`, at position `-1`. Each move steps one place left or one place right. The first move must land on cell `0`, since nothing lies before it. After that the player must stay on the row. Each time the player lands on cell `i`, that cell's score goes up by `points[i]`.

The player makes at most `m` moves and may stop early. Return the largest possible value of the lowest cell score at the end.

## Constraints

- `2 <= points.length <= 5 * 10^4`
- `1 <= points[i] <= 10^6`
- `1 <= m <= 10^9`
