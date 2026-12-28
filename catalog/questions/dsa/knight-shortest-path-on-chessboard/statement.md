A chessboard has `rows` rows and `cols` columns. A knight moves in an L shape: two squares in one direction, then one square to the side. That gives up to eight moves from a square, and a move must land on the board.

Squares are numbered from 0, row by row from the top left. The square in row `r` and column `c` has number `r * cols + c`.

<figure data-figure="question"></figure>

Create a `KnightRoutes` board from `rows` and `cols`. Each call then gives a `start` square and a `target` square:

- `shortest_length` returns the fewest knight moves from the start to the target, or -1 if no route exists.
- `shortest_path` returns one shortest route, as a list of square numbers from the start to the target, both included. Any shortest route is accepted. Return an empty list if no route exists.
- `all_shortest_paths` returns every shortest route once, each as a list like that. The routes may come in any order. Return an empty list if no route exists.

If the start and the target are the same square, the length is 0 and the only route is that one square.

## Constraints

- `3 <= rows <= 8`
- `3 <= cols <= 8`
- `0 <= start < rows * cols`
- `0 <= target < rows * cols`
