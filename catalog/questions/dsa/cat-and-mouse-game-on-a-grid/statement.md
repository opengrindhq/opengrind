Two animals, a cat and a mouse, play on a grid of cells, given as `grid`. Each row of `grid` is the same length. Each cell is one of: `#` (a wall), `.` (open floor), `M` (the mouse), `C` (the cat) or `F` (the food). The characters `M`, `C` and `F` each appear exactly once.

The mouse moves first, then the two take turns. On a turn, an animal either stays where it is, or moves 1 to `jump` cells in one of the four directions (up, down, left or right). `jump` is `mouse_jump` for the mouse and `cat_jump` for the cat. A move may not pass through or land on a wall, and may not leave the grid. An animal may jump over the other animal or over the food.

The game ends the moment one of these happens:
- The cat and the mouse stand on the same cell. The cat wins.
- The cat reaches the food. The cat wins.
- The mouse reaches the food. The mouse wins.
- The mouse has not reached the food after 1000 turns. The cat wins.

Both animals play as well as they can. Return `true` if the mouse wins, otherwise `false`.

## Constraints

- `1 <= rows, cols <= 8`, where `rows` is the length of `grid` and `cols` is the length of each row
- Each row of `grid` uses only the characters `#`, `.`, `M`, `C` and `F`
- `M`, `C` and `F` each appear exactly once in `grid`
- `1 <= cat_jump, mouse_jump <= 8`
