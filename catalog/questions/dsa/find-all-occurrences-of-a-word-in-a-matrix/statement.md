You are given a grid of uppercase letters, `matrix`, with `rows` rows and `cols` columns, and a word, `word`. Here `matrix[r][c]` is the letter in row `r`, column `c`, counting from 0.

A path traces the word when it visits one cell for each letter of the word, in order. The first cell holds the first letter, the second cell holds the second letter, and so on.

Each step moves from a cell to one of its eight neighbours: up, down, left, right, or diagonally. A path can't use the same cell twice, and it can't wrap around from one edge of the grid to the opposite edge.

<figure data-figure="question"></figure>

Return how many paths trace the word, or 0 when none does. Two paths are different when they visit a different sequence of cells. A word of one letter is traced once by each cell that holds it.

## Constraints

- `1 <= rows, cols <= 20`
- `1 <= len(word) <= 8`
- Every letter in `matrix` and in `word` is an uppercase letter from A to Z.
