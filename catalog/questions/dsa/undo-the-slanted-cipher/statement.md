A text is hidden with a slanted grid that has a fixed number of rows, `rows`. The grid's columns are chosen to fit the text.

The original text is written into the grid one character at a time, along diagonals. The first diagonal starts in the top-left cell and runs down and to the right. Each later diagonal starts one cell further right on the top row and also runs down and to the right. A diagonal stops at the bottom row or at the right-hand edge. Cells that the text never reaches stay as spaces.

The grid is then read row by row, from left to right and from the top row down, and joined into one string called `encoded_text`. The grid has `len(encoded_text) / rows` columns.

Given `encoded_text` and `rows`, return the original text. The original text never ends with a space, but it may contain spaces in the middle.

## Constraints

- `0 <= encoded_text.length <= 10^6`
- `encoded_text` has only lowercase letters and spaces.
- `1 <= rows <= 1000`
- `encoded_text.length` is a multiple of `rows`.
- `encoded_text` comes from an original text that has no trailing spaces.
