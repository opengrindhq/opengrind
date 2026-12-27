A warehouse floor is a grid with `m` rows and `n` columns. Each cell is a wall (`#`), an open floor cell (`.`), or one of three special cells: the player `S`, the box `B`, or the target `T`. The cells holding `S`, `B` and `T` are open floor too.

The player walks one cell at a time, up, down, left or right, over open floor. Walls stop the player, and so does the box: the player can't walk onto the box's cell.

To push the box, the player stands right next to it and steps into its cell. The box slides one cell in that same direction. The cell it slides into must be open floor inside the grid. The player then stands where the box was. Each push counts as one move. Walking costs nothing.

Return the fewest pushes that get the box onto the target `T`, or -1 if that can't be done.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 20`, where `m` is the number of rows and `n` the number of columns
- Every row of `grid` has `n` characters, and each character is `.`, `#`, `S`, `B` or `T`
- There is exactly one `S`, exactly one `B` and exactly one `T`
