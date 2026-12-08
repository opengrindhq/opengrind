You get a square grid of whole numbers, `nums`, with the same number of rows and columns. The two diagonals run corner to corner: one from the top-left cell to the bottom-right cell, and one from the top-right cell to the bottom-left cell. When the grid has an odd size, the two diagonals share a middle cell.

Return the largest prime number that sits on at least one diagonal. If neither diagonal holds a prime, return 0.

A prime is a whole number greater than 1 whose only positive divisors are 1 and itself.

## Constraints

- `1 <= nums.length <= 300`
- `nums[i].length == nums.length`
- `1 <= nums[i][j] <= 4 * 10^6`
