A grid has `m` rows, numbered from 0, and `n` columns, numbered from 0. Some cells hold a guard and some hold a wall. Each guard watches in four directions: up, down, left and right. It can see every cell along each of those lines, and its view stops at the first wall or the first other guard it meets.

A cell is guarded when at least one guard can see it. Return the number of cells that hold neither a guard nor a wall and are not guarded.

Guards and walls are given as lists of `[row, column]` pairs. No position appears more than once across both lists.

## Constraints

- `1 <= m, n <= 10^5`
- `2 <= m * n <= 10^5`
- `1 <= guards.length, walls.length <= 5 * 10^4`
- `2 <= guards.length + walls.length <= m * n`
- `guards[i].length == walls[j].length == 2`
- `0 <= row < m` and `0 <= column < n` for every position
