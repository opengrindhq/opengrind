A dungeon is a grid of rooms with `n` rows and `m` columns. `move_time[i][j]` is the second at which room `(i, j)` opens. A step into a room can't start before that second.

You are in the top-left room, `(0, 0)`, at second 0. You are already inside, so that room's own value doesn't hold you back. A step takes you to the room directly above, below, left or right.

The first step takes 1 second, the second takes 2, the third takes 1, and so on, switching each time. A step always takes its full cost, even if you waited before it. You can wait in a room as long as you like.

Return the earliest second at which you can be in the bottom-right room, `(n - 1, m - 1)`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n, m <= 750`
- `0 <= move_time[i][j] <= 10^9`
