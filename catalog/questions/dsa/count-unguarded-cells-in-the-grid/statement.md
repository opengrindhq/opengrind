A grid has `m` rows and `n` columns, both numbered from 0. A cell can hold a guard, hold a wall, or be empty. `guards` and `walls` list the `[row, column]` positions of the guards and the walls. No position appears twice, in one list or across both.

A guard looks up, down, left and right. In each direction it sees every cell up to the first wall or other guard. It can't see past either one.

Return the number of empty cells that no guard sees.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10^5`
- `2 <= m * n <= 10^5`
- `1 <= guards.length, walls.length <= 5 * 10^4`
- `2 <= guards.length + walls.length <= m * n`
- `guards[i].length == walls[j].length == 2`
- `0 <= row < m` and `0 <= column < n` for every position
