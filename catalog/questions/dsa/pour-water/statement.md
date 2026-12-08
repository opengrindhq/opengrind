A row of columns stands on the ground. Column `i` has ground height `heights[i]`, and every column is one unit wide. Past both ends of the row, the walls are infinitely high.

`volume` units of water are poured one at a time. Each unit is dropped onto column `k`, and lands on top of whatever is highest there: the ground or water already in that column. Then the unit moves by these rules, in order:

- If it would eventually settle lower by moving left, it moves left.
- Otherwise, if it would eventually settle lower by moving right, it moves right.
- Otherwise, it stays in its column.

A column's level is its ground height plus the water sitting in it. A unit that stays in its column raises that column's level by one.

Return the level of every column after all the water is poured.

## Constraints

- `1 <= heights.length <= 100`
- `0 <= heights[i] <= 99`
- `0 <= volume <= 2000`
- `0 <= k < heights.length`
