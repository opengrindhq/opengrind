Given an integer `row_index`, return that row of Pascal's triangle as a list, from left to right.

Rows are numbered from zero at the top, and row 0 is `[1]`. Each row has one more entry than the row above it. The first and last entries of every row are 1. Every other entry is the sum of the two entries above it: entry `j` adds entries `j - 1` and `j` of the previous row, counting from zero.

<figure data-figure="question"></figure>

## Constraints

- `0 <= row_index <= 33`
