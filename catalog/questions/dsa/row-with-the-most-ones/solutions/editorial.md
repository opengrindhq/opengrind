## Count the ones in every row

Add up each row. Keep the best row so far, and replace it only when a row has strictly more ones. Because the test is strict, a tie keeps the earlier row, which is the smaller index. If no row has any ones, the best stays at -1.

This takes O(n * m) time and O(1) space. With at most 100 rows of 100 cells, that is about 10,000 steps, which is fast. For this statement's limits, this is a good answer. Say so when you explain it.

## Walk the boundary of the ones

Each row is zeros followed by ones, so a row's ones form a run at its right end. Keep the best count so far. For each new row, do not count it all. Look at the one cell that would have to be a 1 for this row to beat the best: that is the cell `best` steps in from the right end. If it is 0, the row has too few ones and is skipped. If it is 1, count leftward while the ones keep going, and make this row the new best.

Take the first example, `[[0, 1, 1], [0, 0, 1], [0, 0, 0]]`. Start with best 0. Row 0: the cell 1 step in from the right is 1, so count leftward. Two ones, so best is 2 in row 0. Row 1: the cell 3 steps in, index 0, is 0, so skip. Row 2: index 0 is 0, skip. The answer is row 0.

Each count only grows the best, and the best never exceeds the row length. So the total work is O(n + m) time, with O(1) space.
