You are given a list `widths` of 26 values, one per letter. Position 0 holds the pixel width of the letter `a`, position 1 holds the width of `b`, and the pattern continues up to position 25, which holds the width of `z`.

You are also given a string `s` of lowercase letters. Lay the letters of `s` out in order onto rows. A row can hold at most 100 pixels of letters, and a letter is never cut in two. When a letter would push its row past the limit, that letter begins the next row.

Return two values: the number of rows used, and the width in pixels of the final row.

## Constraints

- `widths` has exactly 26 entries.
- Each width is a whole number of pixels from 2 to 10, inclusive.
- `s` holds between 1 and 1000 letters.
- Every letter in `s` is lowercase.
