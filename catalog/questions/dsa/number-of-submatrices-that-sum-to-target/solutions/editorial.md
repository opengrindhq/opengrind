## Check every rectangle

Build a table of sums over the grid, so the total of any block takes four lookups. Then try every choice of top, bottom, left and right edge, and count the blocks whose total is the target. This is correct. For an n by m grid it takes O(n^2 m^2) time and O(nm) space for the table. At 100 by 100 that is about 25 million block checks, against about half a million steps for the next method.

## Fix two rows

Pick a top row and a bottom row. Add up each column between them, so the block becomes a line of column totals. A block is then a run of neighbouring totals on that line, and a run's sum is the difference of two running totals. So at each column, count how many earlier running totals sit exactly target below the current one. Keep a count of every running total seen so far. Start that count with a zero running total, for runs that begin at the first column.

Each pair of rows takes O(m) time, and there are O(n^2) pairs, so the time is O(n^2 m). The table holds at most m + 1 entries, so the space is O(m).

Walk through the first example, `[[1, 2], [3, 4]]` with target 3. For the top row alone, the totals are 1 and 2, so the running totals are 0, 1 and 3. The running total 3 sits 3 above 0, so one run matches: the top row. For the bottom row alone, the totals are 3 and 4, with running totals 0, 3 and 7. The 3 sits 3 above 0, so the cell holding 3 matches. Both rows together give totals 4 and 6, which match nothing. The answer is 2.
