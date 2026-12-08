A file's contents are given as one string `text`. Its lines are separated by newline characters (`\n`), and lines are numbered from 0, so the first line is number 0.

Delete the line with number `index`, then return the contents that remain, with the remaining lines still separated by newline characters.

A file with no newline characters has one line. A newline at the very end starts one more, empty line, so `a\nb\n` has three lines. An empty string is a file with one empty line.

## Constraints

- The text has at most 100,000 lines, and each line has at most 10 characters.
- `0 <= index`, and `index` is less than the number of lines in `text`.
