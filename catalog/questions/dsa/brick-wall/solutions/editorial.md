## Count the joins at each position

A line that runs along a join in some row passes that row without cutting a brick. A line that runs through the middle of a brick cuts it. So the bricks a line crosses are the number of rows, minus the rows that have a join exactly where the line is.

Walk each row from left to right, keeping a running total of brick widths. Every running total before the row's last brick is a join position. Keep a hash map from position to how many rows have a join there. The best line sits on the position with the highest count. The answer is the number of rows minus that highest count.

The last brick of each row ends at the wall's side, so it is skipped. A row with a single brick has no joins and adds nothing.

On the first example, `wall = [[2, 1, 3], [3, 3], [1, 4, 1], [3, 2, 1]]`:

| Row | Joins (running totals) | Map after the row |
|---|---|---|
| 1 | 2, 3 | 2→1, 3→1 |
| 2 | 3 | 2→1, 3→2 |
| 3 | 1, 5 | 1→1, 2→1, 3→2, 5→1 |
| 4 | 3, 5 | 3→3, 5→2 and the rest |

The highest count is 3, at position 3. The answer is 4 − 3 = 1.

Every brick is visited once, so the time is O(B), where B is the total number of bricks, and the space for the map is also O(B).
