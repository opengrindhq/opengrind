There is a dungeon of rooms laid out as a grid with `n` rows and `m` columns. You get `move_time`, an `n` by `m` grid, where `move_time[i][j]` is the earliest second at which you may start moving into room (i, j).

You start in the top-left room, (0, 0), at second 0. Each step moves you to a room that shares a wall with your current room: up, down, left or right. Steps alternate in cost. The first step takes 1 second, the second takes 2 seconds, the third takes 1 second again, and so on. A step may start only at or after the opening second of the room you enter, and then it takes its full cost. You can wait as long as you need before any step.

Return the earliest second at which you can reach the bottom-right room, (n - 1, m - 1).

## Constraints

- `2 <= n, m <= 750`
- `0 <= move_time[i][j] <= 10^9`
