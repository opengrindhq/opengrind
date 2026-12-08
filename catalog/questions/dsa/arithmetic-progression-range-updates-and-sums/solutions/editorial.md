## Walk every cell

For an update, add the right amount to each cell in the range, one cell at a time. For a sum, add up the cells in the range. Both are correct. But one update can touch all 100,000 cells, and so can one sum, so with 100,000 operations the work gets far too large. This is O(N) time per operation and O(N) space.

## Turn each update into a line

Look at what one update does to the row. Position `p` in the range gets `val - l + p`. That is a constant, `val - l`, plus the position itself. So an update adds a straight line over its range.

Store each part as a difference array: one for the constants, one for the multipliers of the position. An update puts its change in at position `l` and takes it back out at position `r + 1`. Summing a difference array gives the value at each position, and summing those values gives the running total.

Working out the total up to position `x` gives a formula that needs four running sums: the constants, the constants times their position, the multipliers, and the multipliers times a triangular number. Each of these four is kept in a Fenwick tree, so each update and each sum costs O(log N) time. The space is O(N).

Walkthrough on `arr = [1, 2, 3, 4, 5]` with `update(2, 4, 10)`. The constant is `10 - 2 = 8`, so position 2 gets 8 + 2 = 10, position 3 gets 11, and position 4 gets 12. The row is now 1, 12, 14, 16, 5. The starting sum is 15 and 33 was added, so `range_sum(1, 5)` returns 48.
