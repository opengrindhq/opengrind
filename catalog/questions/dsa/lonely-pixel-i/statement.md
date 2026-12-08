A picture is a grid with `m` rows and `n` columns. Each cell is either a black pixel, written `'B'`, or a white pixel, written `'W'`.

A black pixel is lonely when no other black pixel shares its row and no other black pixel shares its column. A black pixel that has a black neighbour in its row, or one in its column, is not lonely.

Return the number of lonely black pixels.

## Constraints

- `1 <= m, n <= 500`
- Each cell of `picture` is `'W'` or `'B'`.
