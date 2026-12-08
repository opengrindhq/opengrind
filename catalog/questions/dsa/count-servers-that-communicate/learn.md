## Pattern

Count each line once, then read every item against its line's count.

## Key insight

A server's company depends only on how many servers share its row and its column. Two arrays of totals, built in one pass, answer that for every server.

## Questions that lead there

1. Pick one server. What do you need to check to know whether it has company?
2. Does a server two cells away count? Does one at the far end of the row?
3. How many lines does a server belong to?
4. If you knew how many servers each row holds, could you answer for a server without looking along the row again?
5. What would you need to store for every row and every column?

## Traps

- **Only neighbours count.** Ask whether two servers with an empty cell between them can talk. Let them run `gap-in-row`.
- **Only rows.** Ask what happens to two servers stacked in one column. Let them run `column-pair`.

## Prerequisites

- Nested lists as a grid, and walking every cell.
- Counting with an array, one slot per row and per column.
