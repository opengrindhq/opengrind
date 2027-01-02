A file's contents are given as one string `text`. A newline character (`\n`) separates each line from the next. Lines are numbered from 0, so the first line is line 0.

Delete line `index` and return the text that remains. The other lines stay in order, with one newline between each line and the next.

<figure data-figure="question"></figure>

A line can be empty, and it still counts:

- Two newlines side by side have an empty line between them.
- A newline at the very end starts one more, empty line, so `a\nb\n` has three lines.
- An empty string is a file with one empty line.

If the file has only one line, return an empty string.

## Constraints

- `text` has at most 100,000 lines, and each line has at most 10 characters.
- `0 <= index`, and `index` is less than the number of lines in `text`.
