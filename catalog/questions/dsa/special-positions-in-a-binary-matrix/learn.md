## Pattern

Count first, decide second. One pass counts the 1s in each row and each column, and a second pass checks each 1 against its two counts.

## Key insight

A 1 only needs to know whether another 1 shares its row or its column, not where it is. A count of 1 means the cell itself is the only one there. Every cell in a row shares that row's count, so it is worked out once.

## Questions that lead there

1. Show `question`. Which cell is special, and why is the 1 in the middle row not?
2. How would you check one 1 with no cleverness at all? Show `look-around`, then step through it.
3. The 1 at row 1, column 0 has a clear row. Why did the search go on?
4. The first two 1s sit in the same row. What does the second search read that the first one read already?
5. What is the least you would need to know about a row to settle the 1s in it? Would one number do?
6. How do you fill those numbers for every row and column while reading each cell once? Show `count` and step through it.
7. The middle row raised the count of column 0. What does that say about deciding before the pass is over?
8. A 1 has a row count of 1. Which cell was counted?
9. Show `check` and step through it. Why must both counts be 1?
10. Look at the 0 at row 1, column 3. What are its two counts, and why isn't it counted?

## Traps

- **Checking only the row.** Ask: "Can another 1 sit in this cell's column?" Let them run `column-clash`.
- **Leaving out the last row.** Ask which rows the column counts have read. Let them run `two-diagonal-ones`.
- **Not skipping the cell itself in the search.** Ask: "Which 1 does the search meet when it reaches its own column?" Let them run `single-one`.
- **Looking only at the counts, not at the cell.** Ask whether a 0 can have two counts of 1. Let them run `two-diagonal-ones`.
- **Deciding while still counting.** Ask what a later row can do to a column's count. Let them run `column-clash`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Keeping counts in an array, one place for each row or column.
