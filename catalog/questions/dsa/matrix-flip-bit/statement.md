You are given a square matrix with `n` rows and `n` columns. Each cell holds 0 or 1.

Go through the cells in any order. Whenever a cell holds 0, flip every 1 in that cell's row and every 1 in its column. A flip turns a 1 into a 0 and nothing else. Only the zeros in the original matrix trigger flips, so a 1 that became 0 by flipping does not trigger anything. A cell is flipped at most once, even when several zeros reach it.

Return the total number of cells flipped over the whole matrix.

## Constraints

- `0 <= n <= 100`
- Each row has `n` values, and each value is 0 or 1.
