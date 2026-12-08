A chessboard has `rows` rows and `cols` columns. A knight moves in an L shape: two squares in one direction and then one square sideways, in any of the eight ways it can go. Squares are numbered from 0, row by row from the top left, so the square in row `r` and column `c` has number `r * cols + c`.

Create a board from `rows` and `cols`. Then, for a start square and a target square, answer three questions:

- `shortest_length`: the fewest knight moves from the start to the target. Return -1 if no route exists.
- `shortest_path`: one shortest route, as a list of square numbers that begins with the start and ends with the target. Any shortest route is accepted. Return an empty list if no route exists.
- `all_shortest_paths`: every shortest route, each as a list of square numbers. The routes may come in any order. Return an empty list if no route exists.

If the start and the target are the same square, the length is 0 and the route is just that square.

## Constraints

- `3 <= rows <= 8`
- `3 <= cols <= 8`
- `0 <= start < rows * cols`
- `0 <= target < rows * cols`
