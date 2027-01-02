You are given a `matrix` of digits and a smaller or equal-sized `pattern`. Find the first block of the matrix, the same size as the pattern, that matches it.

The pattern is a list of strings, one string per row. Each character is a digit or a lowercase letter, and it is compared with the matrix cell in the same place of the block:

- A digit matches only that same digit.
- A letter stands for one digit. Inside a block, the same letter must always stand for the same digit, and two different letters must stand for different digits.
- A letter may stand for a digit that is also written in the pattern.

Each block is tried on its own, so a letter can stand for another digit in another block.

A block is named by its top-left corner, `[row, col]`, counted from 0. Try the corners row by row from the top, and left to right within a row. Return the first corner whose block matches, or `[-1, -1]` if there is none.

<figure data-figure="question"></figure>

## Constraints

- `1 <= matrix.length <= 50`, and `1 <= matrix[0].length <= 50`
- Every row of `matrix` has the same length, and `0 <= matrix[i][j] <= 9`
- `1 <= pattern.length <= matrix.length`, and `1 <= pattern[0].length <= matrix[0].length`
- Every row of `pattern` has the same length, and each character is a digit `0` to `9` or a lowercase letter `a` to `z`
