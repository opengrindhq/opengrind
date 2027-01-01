A cat and a mouse play on a grid of cells, given as `grid`. Every row has the same length. Each cell is `#` (a wall), `.` (open floor), `M` (the mouse), `C` (the cat) or `F` (the food).

<figure data-figure="question"></figure>

The mouse moves first, then the two take turns. On its turn, an animal stays where it is, or moves 1 to `jump` cells up, down, left or right. `jump` is `mouse_jump` for the mouse and `cat_jump` for the cat. A move can't pass through a wall, land on one, or leave the grid. An animal may jump over the other animal or over the food.

The game ends as soon as one of these happens:

- The cat and the mouse are on the same cell. The cat wins.
- The cat reaches the food. The cat wins.
- The mouse reaches the food. The mouse wins.
- 1000 turns have passed and the mouse has not reached the food. The cat wins.

Both animals play as well as they can. Return `true` if the mouse wins, otherwise `false`.

## Constraints

- `1 <= rows, cols <= 8`, where `rows` is the length of `grid` and `cols` is the length of each row
- Each row of `grid` uses only the characters `#`, `.`, `M`, `C` and `F`
- `M`, `C` and `F` each appear exactly once in `grid`
- `1 <= cat_jump, mouse_jump <= 8`
