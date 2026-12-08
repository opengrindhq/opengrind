Produce a square board with `2^n` rows and `2^n` columns, given `n`. Place the integers 0 through `4^n - 1` into its cells, one per cell, so that the board follows the layering below.

Cut the board into four equal corner regions: upper-left, upper-right, lower-left and lower-right. The board is valid when the values in the upper-right region are all below the values in the lower-right region, those are all below the values in the lower-left region, and those are all below the values in the upper-left region.

Each region must also obey the same layering on its own four equal parts, repeating down to single cells.

Return the board as a list of rows, top row first. The layering determines the board uniquely, so return that one.

## Constraints

- `0 <= n <= 8`
