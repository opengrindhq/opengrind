You get a grid of whole numbers with `m` rows, and every row has `n` numbers. You also get a whole number `target`.

From each row, pick exactly one number. Add up your picks to get a total. The gap between `target` and the total is the absolute difference of the two numbers.

Return the smallest gap you can reach by choosing one number from every row.

## Constraints

- `1 <= m, n <= 70`
- `1 <= mat[i][j] <= 70`
- `1 <= target <= 800`
