A board is a square grid with `n` rows and `n` columns. Its squares are numbered from 1 to n² in a zig-zag. Square 1 is at the bottom left. The bottom row runs left to right, the row above it runs right to left, and the rows keep alternating.

Each cell of the grid holds either -1 or a square number. A square number means that cell starts a snake or a ladder, and it names where that snake or ladder sends you. Square 1 and square n² never start a snake or a ladder.

You start on square 1. On each turn you roll a six-sided die and move. From your current square, choose a square between 1 and 6 squares ahead, but never past square n². If the chosen square starts a snake or a ladder, you must go to its destination. You take at most one snake or ladder per roll, so if that destination also starts one, you stay where you landed. You win when you reach square n².

Return the fewest rolls needed to reach square n². If it cannot be reached, return -1.

## Constraints

- `2 <= n <= 20`, where `n` is the number of rows and columns.
- Each cell is either -1 or a square number from 1 to n².
- Square 1 and square n² never start a snake or a ladder.
