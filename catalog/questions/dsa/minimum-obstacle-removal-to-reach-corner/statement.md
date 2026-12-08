A city map is a grid of `m` rows and `n` columns. Each cell is either open ground, written `0`, or a wall, written `1`. A wall can be knocked down.

You start in the top-left cell and want to reach the bottom-right cell. Each move takes you one cell up, down, left or right. You may step onto open ground for free. Stepping onto a wall is allowed, but you must knock that wall down first, and each wall costs one knock-down. A wall you have knocked down stays open.

Return the fewest walls you must knock down to get from the top-left cell to the bottom-right cell.

## Constraints

- `1 <= m, n <= 10^5`, where `m` is the number of rows and `n` is the number of columns
- `2 <= m * n <= 10^5`
- Every cell is `0` or `1`
- The top-left cell and the bottom-right cell are `0`
