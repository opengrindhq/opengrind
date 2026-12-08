## Recount the row and column for every cell

For a cell in row `i` and column `j`, the score needs four numbers: the ones in row `i`, the ones in column `j`, and the zeros in each. The zeros are the length of the line minus its ones. So the cell can be scored by counting its row and its column directly, one line at a time.

Doing that for every cell means counting a row of length `n` and a column of length `m` each time. The total is O(mn(m + n)) time. That's fine for a small grid, but a 1 × 100,000 grid takes about 10¹⁰ steps.

## Count each row and column once

The score splits into two parts. The row part depends only on the row, and the column part depends only on the column. So count the ones in each row and each column once, then combine them for each cell:

- row part: `ones_in_row - (n - ones_in_row)`
- column part: `ones_in_column - (m - ones_in_column)`
- score: row part + column part

Counting takes O(mn) time, and so does writing the answer, which has `mn` cells. The extra space is O(m + n) for the two lists of counts.

Walk through `[[1, 0, 1, 1], [0, 0, 1, 0]]`. There are `m = 2` rows and `n = 4` columns. The row ones are 3 and 1. The column ones are 1, 0, 2 and 1. Row 0 has part 3 - 1 = 2, and row 1 has part 1 - 3 = -2. Column 2 has part 2 - 0 = 2, and column 1 has part 0 - 2 = -2. So cell (0, 2) scores 2 + 2 = 4, and cell (1, 1) scores -2 + -2 = -4.
