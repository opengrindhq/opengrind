## Pattern

Count first, decide second. One pass counts the black pixels in each row and each column, and a second pass checks each black pixel against its two counts.

## Key insight

A pixel only needs to know whether another black pixel shares its row or its column, not where it is. A count of 1 means the pixel itself is the only one there. Every pixel in a row shares that row's count, so it is worked out once.

## Questions that lead there

1. Show `question`. Which pixel is lonely, and why is the one at row 0, column 1 not?
2. How would you check one black pixel with no cleverness at all? Show `look-around`, then step through it.
3. The first pixel is alone in its row. Why did the search go on?
4. Two black pixels sit in the same column. What does the second search read that the first one read already?
5. What is the least you would need to know about a row to settle its pixels? Would one number do?
6. How do you fill those numbers for every row and column while reading each cell once? Show `count` and step through it.
7. A black pixel's row count is 1. Which pixel is that one?
8. Show `check` and step through it. Why must both numbers be 1?
9. Look at the white cell at row 0, column 0. What are its two counts, and why isn't it counted?

## Traps

- **Checking only the row.** Ask: "Can another black pixel sit in this pixel's column?" Let them run `lonely-trap`.
- **Accepting either check.** Ask: "A pixel is alone in its row but shares its column. Is it lonely?" Let them run `tall-column`.
- **Looking only at the counts, not at the cell.** Ask whether a white cell can have two counts of 1. Let them run `example-1`.
- **Deciding while still counting.** Ask what a later row can do to a column's count. Let them run `tall-column`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Keeping counts in an array, one place for each row or column.
