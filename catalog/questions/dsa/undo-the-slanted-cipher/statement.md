A text is hidden with a slanted grid that has a fixed number of rows, `rows`.

The text is written into the grid one character at a time, along diagonals. The first diagonal starts in the top-left cell. Each later one starts one cell further right on the top row. Every diagonal runs down and to the right, and stops at the bottom row or the right-hand edge. The text fills one diagonal to its end, then moves to the next. Cells that the text never reaches hold spaces.

The grid is then read row by row, from the top row down and from left to right. That gives one string, `encoded_text`. The grid has `len(encoded_text) / rows` columns.

<figure data-figure="question"></figure>

Given `encoded_text` and `rows`, return the original text. It may contain spaces, and may even start with one, but it never ends with a space. If `encoded_text` is empty, return an empty string.

## Constraints

- `0 <= encoded_text.length <= 10^6`
- `encoded_text` has only lowercase letters and spaces.
- `1 <= rows <= 1000`
- `encoded_text.length` is a multiple of `rows`.
- `encoded_text` comes from an original text that has no trailing spaces.
