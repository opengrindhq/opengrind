Picture a floor plan with `m` rows and `n` columns, stored as `rooms`. Each cell is one of three kinds:

- `-1`: a wall, which nothing can pass through.
- `0`: a gate.
- `2147483647`: an open room whose distance is still unknown.

For every open room, write the number of steps to the closest gate. Steps go up, down, left or right and may not cross walls. A room that no gate can reach keeps the value `2147483647`.

Change `rooms` in place. The function returns nothing.

## Constraints

- `1 <= m, n <= 250`
- Each cell is `-1`, `0`, or `2147483647`.
- Every real distance is less than `2147483647`.
