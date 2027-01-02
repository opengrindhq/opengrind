You have an `m` by `n` grid of positive integers. `grid[i][j]` is the value in row `i` and column `j`. Row 0 is at the top and column 0 is at the left. Values may repeat.

A move goes from one cell to a different cell that is further down, further right, or both. It never goes up or left. The two cells do not need to be next to each other. Moving from a cell holding `c1` to a cell holding `c2` scores `c2 - c1`, which can be negative.

<figure data-figure="question"></figure>

Start in any cell and make at least one move. Your total score is the sum of the scores of your moves.

Return the highest total score you can get. It is negative when every move loses points.

## Constraints

- `2 <= m, n <= 1000`
- `4 <= m * n <= 10^5`
- `1 <= grid[i][j] <= 10^5`
