A row of columns stands on the ground. Column `i` is `heights[i]` high and one unit wide. Past both ends of the row, the walls are infinitely high.

`volume` units of water are poured onto column `k`, one at a time. A column's **level** is its ground height plus the water sitting in it. Water moves from a column to the next one only when the next one's level is no higher.

Each unit lands on column `k` and settles by these rules, in order:

- If moving left can take it to a level lower than column `k`'s, it goes left.
- Otherwise, if moving right can take it to a level lower than column `k`'s, it goes right.
- Otherwise, it stays in column `k`.

On the side it goes to, the unit settles in the lowest column it can reach. If several are equally low, it takes the one closest to `k`. That column's level goes up by one before the next unit is poured.

<figure data-figure="question"></figure>

Return the level of every column after all the water is poured.

## Constraints

- `1 <= heights.length <= 100`
- `0 <= heights[i] <= 99`
- `0 <= volume <= 2000`
- `0 <= k < heights.length`
