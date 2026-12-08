## Follow each ball row by row

Each ball can be followed on its own. Start at the top of its column. In the current row, the mirror in the ball's cell sends it one column over. Check the cell it moves into. If that cell is off the box, or its mirror points back the way the ball came, the ball is stuck. Otherwise the ball drops into the row below, in the column it has just reached, and the same check runs again. If the ball gets through the last row, the column it is in is its answer.

A ball visits at most `m` rows, and there are `n` balls, so the work is O(m × n) time. The only memory beyond the box is the answer list: O(n) space.

On the first example, `[[1, 1, -1], [-1, 1, 1], [1, -1, -1]]`, here is the ball from column 0:

| Row | Column in | Mirror | Next column | Next cell's mirror | Result |
|---|---|---|---|---|---|
| 0 | 0 | 1 | 1 | 1, same way | drop to row 1 |
| 1 | 1 | 1 | 2 | 1, same way | drop to row 2 |
| 2 | 2 | -1 | 1 | -1, same way | leaves at column 1 |

So the answer for ball 0 is 1. Balls 1 and 2 each meet a mirror that sends them straight back, so their answers are -1.
