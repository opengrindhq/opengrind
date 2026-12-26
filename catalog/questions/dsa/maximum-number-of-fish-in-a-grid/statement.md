You are given a grid of integers. A cell holding 0 is land. A cell holding a number above 0 is water, and the number is how many fish are in it.

A fisher picks one water cell to start in. They catch all the fish in the cell they are on, and can move to a water cell directly above, below, left or right. They can never step on land or move diagonally. They can make as many moves as they like, and may go back over cells they have already fished.

Return the most fish the fisher can catch from the best starting cell. If the grid has no water, return 0.

The picture shows the last example. The best start is in the pair of cells at the top right, which holds 6 + 5 = 11 fish.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10`, where `m` is the number of rows and `n` is the number of columns.
- Every row has the same length.
- `0 <= grid[i][j] <= 10`
