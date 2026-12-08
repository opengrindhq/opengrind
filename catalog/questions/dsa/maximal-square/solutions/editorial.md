## Grow a square from each corner

Try every cell as the top left corner of a square. From there, check squares of side 1, then 2, then 3, and keep growing while every cell of the bigger square is a 1. The largest side found over all corners gives the answer, and its square is the area.

This is correct, and it is easy to see why. But each check rescans the whole square, and the squares can be up to 300 cells wide. On a full grid of ones, that is billions of cell checks. It is O(m · n · min(m, n)³) time.

## Build the answer cell by cell

Give every cell a number: the side of the largest all-ones square whose bottom right corner is that cell. A cell holding 0 gets 0. A cell holding 1 can only be as big as the squares that end at the cell above, the cell to its left, and the cell diagonally up and left, plus one. Take the smallest of those three and add one.

Each number needs only three earlier numbers, so one pass over the grid fills the whole table. Keep only the previous row and the current row, so the space is O(n). The answer is the largest number in the table, squared. The time is O(m · n).

On `[["1", "1", "0", "1"], ["1", "1", "1", "1"], ["0", "1", "1", "1"]]`, the numbers per row are:

| Row | Numbers |
|---|---|
| 0 | 1 1 0 1 |
| 1 | 1 2 1 1 |
| 2 | 0 1 2 2 |

The largest number is 2, so the area is 4.
