You are given a grid `rooms` with `m` rows and `n` columns. Each cell holds one of three numbers:

- `-1` is a wall. You can't walk through it.
- `0` is a gate.
- `2147483647` is an open room whose distance isn't known yet.

For every open room, write in its cell the fewest steps from it to a gate. A step moves one cell up, down, left or right, never diagonally, and never onto a wall.

<figure data-figure="question"></figure>

A room that can't reach any gate keeps the value `2147483647`. There may be no gate at all. Walls and gates stay as they are.

Change `rooms` in place. The function returns nothing.

## Constraints

- `1 <= m, n <= 250`
- Every row has the same length.
- Each cell is `-1`, `0` or `2147483647`.
