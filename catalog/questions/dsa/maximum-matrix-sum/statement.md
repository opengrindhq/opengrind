You have a square grid of integers with `n` rows and `n` columns. You may make the following move as often as you like: pick two cells that share a side (up, down, left or right) and flip the sign of both numbers. A number that is positive becomes negative, and a negative number becomes positive. Zero stays zero.

Return the largest total of all the numbers in the grid that you can reach.

## Constraints

- `n == matrix.length == matrix[i].length`
- `2 <= n <= 250`
- `-10^5 <= matrix[i][j] <= 10^5`
