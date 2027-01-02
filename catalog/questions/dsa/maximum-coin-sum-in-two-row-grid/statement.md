You have a grid of coins with two rows. `grid[0][j]` is the value of the top coin in column `j`, and `grid[1][j]` is the value of the bottom coin.

Pick coins so that no two picked coins touch. Two coins touch when they are next to each other in any of the eight directions: left, right, up, down or diagonal.

<figure data-figure="question"></figure>

Return the largest total value you can pick. You may pick no coins, for a total of 0.

## Constraints

- `grid.length` is 2
- `1 <= grid[0].length <= 10^5`, and both rows have the same length
- `0 <= grid[i][j] <= 10^4`
- The answer is at most 500,000,000, so it fits in a 32-bit integer.
