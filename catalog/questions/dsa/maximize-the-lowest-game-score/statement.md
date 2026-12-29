A row has `n` cells, numbered from `0` to `n - 1`. You are given a list `points` of `n` integers, one for each cell, and an integer `m`. Every cell starts with a score of 0.

A player starts just before cell `0`. Each move is one step to the right or to the left. The first move lands on cell `0`, and after that the player never leaves the row. Every time the player lands on cell `i`, that cell's score goes up by `points[i]`.

<figure data-figure="question"></figure>

The player makes at most `m` moves. Return the highest value the lowest cell score can have at the end. It is 0 when `m` moves are too few to land on every cell.

## Constraints

- `2 <= points.length <= 5 * 10^4`
- `1 <= points[i] <= 10^6`
- `1 <= m <= 10^9`
