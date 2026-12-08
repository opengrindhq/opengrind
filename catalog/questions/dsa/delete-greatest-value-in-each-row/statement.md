You are given an `m` by `n` grid of positive whole numbers. Play rounds until the grid is empty. In each round, take one largest value out of every row. If a row holds several copies of its largest value, any one of them can go. The largest of the values taken out in a round is that round's score. Every row loses one value per round, so the grid loses one column per round.

Return the sum of the scores of all the rounds.

## Constraints

- `1 <= m, n <= 50`
- `1 <= grid[i][j] <= 100`
- Every row has the same length, `n`.
