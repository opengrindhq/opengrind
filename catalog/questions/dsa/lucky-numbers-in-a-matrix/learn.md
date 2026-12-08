## Pattern

Summarize each row and each column once, then test every cell against two summaries.

## Key insight

A cell's test depends only on its row's smallest value and its column's largest value. Those are the same for every cell in the row or column, so you can compute them once.

## Questions that lead there

1. How many times does the brute force scan the same row or column?
2. What single number describes a whole row for this test? What describes a whole column?
3. Does a cell need to be the smallest in its row, or the largest in its column, or both?
4. Once you have those summaries, how much work does each cell take?

## Traps

- **Only checking the row.** Ask: "Is the smallest value in a row always the largest in its column?" Let them run `row-minimums-trap`.
- **Only checking the column.** Ask what the second test is for. Let them run `column-maximums-trap`.

## Prerequisites

- Nested loops over a two-dimensional grid.
- Finding the minimum and maximum of a list in one pass.
