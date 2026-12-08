A crate is a grid of cells with some rows and some columns. Each cell holds a stone `#`, a fixed obstacle `*`, or nothing `.`.

Turn the crate a quarter turn clockwise. Gravity then pulls every stone straight down. A stone keeps falling until it rests on an obstacle, on another stone, or on the floor of the crate. Obstacles never move.

Return the crate after the turn and the falling. It has as many rows as the original had columns, and as many columns as the original had rows.

## Constraints

- `1 <= m, n <= 500`, where the original crate has `m` rows and `n` columns
- Each cell is `#`, `*` or `.`
