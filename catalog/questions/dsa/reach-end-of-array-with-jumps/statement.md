You stand on cell 0 of a row of cells. Each cell is either safe (true) or an obstacle (false). Cell 0 is always safe.

From your current cell `i`, you may move to cell `i + 1`, to cell `i - 1`, or to cell `i + m`. You may only land on a safe cell, and you may never leave the row.

Return true if you can reach the last cell, otherwise return false. If the last cell is an obstacle, the answer is false.

## Constraints

- `2 <= cells.length <= 10^5`
- `1 <= m <= 10^5`
- `cells[0]` is true
