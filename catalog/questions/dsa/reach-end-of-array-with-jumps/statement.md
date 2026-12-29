You stand on cell 0 of a row of cells. `cells[i]` is `true` if cell `i` is safe and `false` if it is an obstacle.

From cell `i` you may move to one of three cells:

- cell `i + 1`, one step right
- cell `i - 1`, one step left
- cell `i + m`, a jump to the right

You may land only on safe cells, and never outside the row. You may land on the same cell more than once. A jump passes over the cells in between, so they can be obstacles.

The picture shows the second example, with the three moves from cell 2.

<figure data-figure="question"></figure>

Return `true` if you can get to the last cell, and `false` if you can't. If the last cell is an obstacle, the answer is `false`.

## Constraints

- `2 <= cells.length <= 10^5`
- `1 <= m <= 10^5`, so `m` can be longer than the row
- `cells[0]` is `true`
