You have a grid of integers with `n` rows and `n` columns. In one move, you pick two cells that share a side and flip the sign of both numbers. A positive number becomes negative, a negative number becomes positive, and zero stays zero.

<figure data-figure="question"></figure>

You may make as many moves as you like, including none, and pick the same cells again. Return the largest total of all the numbers in the grid that you can reach.

## Constraints

- `n == matrix.length == matrix[i].length`
- `2 <= n <= 250`
- `-10^5 <= matrix[i][j] <= 10^5`
