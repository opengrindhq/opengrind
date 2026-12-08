A matrix of digits and a pattern are given. Find the first place where a block of the matrix, the same size as the pattern, matches the pattern.

Each pattern cell is either a digit or a lowercase letter. A digit cell matches only that exact digit in the matrix. A letter stands for a digit. The same letter must always stand for the same digit, and two different letters must never stand for the same digit. A letter may stand for a digit that also appears as a fixed digit cell in the pattern.

Blocks are identified by their top-left corner. Check the corners in row-major order: top to bottom, and left to right within a row. Return `[row, col]` of the first block that matches, or `[-1, -1]` if no block matches.

## Constraints

- `1 <= matrix.length <= 50`, and `1 <= matrix[0].length <= 50`
- Every row of `matrix` has the same length, and `0 <= matrix[i][j] <= 9`
- `1 <= pattern.length <= matrix.length`, and `1 <= pattern[0].length <= matrix[0].length`
- Every row of `pattern` has the same length, and each cell is one character: a digit `0` to `9` or a lowercase letter `a` to `z`
