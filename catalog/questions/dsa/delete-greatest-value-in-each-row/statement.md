You are given an `m` by `n` grid of positive whole numbers. Play rounds until the grid is empty.

In each round, take the largest value left out of every row. If a row holds several copies of it, take just one of them. The round's score is the largest of the values taken out in that round.

Return the sum of the scores of all the rounds.

The picture shows the grid of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 50`
- `1 <= grid[i][j] <= 100`
- Every row has the same length, `n`.
