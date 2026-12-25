## Pattern

Count each row and each column once, then judge every item by the counts of its own two lines.

## Key insight

A server only needs to know whether another server shares its row or its column, not where it is. The server itself is in both totals, so a total above 1 means company. Every server in a row shares that row's total, so it is worked out once.

## Questions that lead there

1. Show `question`. Which servers count, and why is the one at row 2, column 3 left out?
2. How would you check one server with no cleverness at all? Show `look-around`, then step through it.
3. The first server found company partway along its row and never read its column. Why was that safe?
4. Two servers sit in the same row. What does the second search read that the first one read already?
5. What is the least you would need to know about a row to settle its servers? Would one number do?
6. How do you fill those numbers for every row and column while reading each cell once? Show `totals` and step through it.
7. A server's row total is 1. Which server is that one?
8. Show `check` and step through it. Must both totals be more than 1, or is one enough?
9. The server at row 0, column 2 has company in both its lines. How many times is it counted?

## Traps

- **Looking only at the cells that touch.** Ask whether two servers with an empty cell between them can communicate. Let them run `gap-in-row`.
- **Checking only the row.** Ask: "What about two servers in one column?" Let them run `column-pair`.
- **Testing for a total of at least 1.** Ask who is always included in a server's own row total. Let them run `lone-cell`.
- **Adding up the totals instead of counting servers.** Ask what happens to a server with company in both lines. Let them run `example-1`.
- **Deciding while still counting.** Ask what a later row can do to a column's total. Let them run `column-pair`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Keeping counts in an array, one place for each row or column.
