A snake moves around a board with `height` rows and `width` columns. Rows are numbered from 0 at the top and columns from 0 at the left. At the start the snake is one cell long, sitting at row 0, column 0.

Food items are listed in `food`, where `food[i]` is the `[row, col]` of the i-th item. Food appears one item at a time: the next item shows up only after the snake eats the current one. A new item never appears on a cell the snake occupies.

Each move takes the head one cell in one direction: `U` (up), `D` (down), `L` (left) or `R` (right). If the head lands on food, the snake grows by one cell and the score rises by 1. Otherwise the snake keeps its length and the tail moves along.

The game ends when the head leaves the board, or when the head lands on a cell the body occupies after the move. Moving into the cell the tail has just vacated is allowed, because the tail has moved on.

Implement `move(direction)`: it returns the score after the move, or `-1` if the game is over. Once the game is over, every later call returns `-1`.

## Constraints

- `1 <= width, height <= 10`
- `1 <= food.length <= 50`, and each entry is a `[row, col]` inside the board.
- `direction` is `U`, `D`, `L` or `R`.
- At most 10^4 calls to `move`.
