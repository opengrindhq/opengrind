A snake moves on a board with `height` rows and `width` columns. Rows are numbered from 0 at the top, and columns from 0 at the left. The snake starts one cell long, at row 0, column 0.

`food` lists the food items in order, each as `[row, col]`. Only one item is on the board at a time: the next one shows up once the snake eats the current one. An item never shows up on a cell the snake is on. When the list runs out, no more food appears.

Implement the class `SnakeGame`:

- `SnakeGame(width, height, food)` sets up the board. The width comes first.
- `move(direction)` moves the head one cell: `U` (up), `D` (down), `L` (left) or `R` (right). It returns the score after the move, or `-1` if the game is over.

In one move:

- If the head lands on the food, the snake grows by one cell, its tail stays where it is, and the score goes up by 1.
- Otherwise the snake keeps its length: its tail leaves its cell in the same move.
- The game ends if the head leaves the board, or lands on a cell the snake's body still covers after the tail has moved. The cell the tail just left is free.

Once the game is over, every later call returns `-1`.

The picture shows the first example's board at the start.

<figure data-figure="question"></figure>

## Constraints

- `1 <= width, height <= 10`
- `1 <= food.length <= 50`, and each item is a cell of the board.
- `direction` is `U`, `D`, `L` or `R`.
- There are at most `10^4` calls to `move`.
