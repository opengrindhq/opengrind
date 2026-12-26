You are writing a string `s` of lowercase letters on lines that are each 100 pixels wide.

The list `widths` holds 26 numbers, one for each letter. Position 0 is the width in pixels of `a`, position 1 is the width of `b`, and so on up to position 25 for `z`.

Write the letters in order, from left to right. A line holds at most 100 pixels, and exactly 100 is allowed. A letter is never cut in two. When the next letter would take the line past 100 pixels, that letter starts a new line.

Return a list of two integers: how many lines are used, and the width in pixels of the last line.

<figure data-figure="question"></figure>

## Constraints

- `widths` has exactly 26 entries.
- Each width is an integer from 2 to 10.
- `s` holds between 1 and 1000 letters.
- Every letter in `s` is lowercase.
