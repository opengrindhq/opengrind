A crate is a grid of cells. Each cell holds a stone `#`, a fixed obstacle `*`, or nothing `.`.

Turn the crate a quarter turn clockwise. The top row becomes the right-hand column, with its left end at the top.

Gravity then pulls every stone straight down. A stone falls until it rests on an obstacle, on another stone, or on the floor of the crate. Obstacles turn with the crate but never fall.

<figure data-figure="question"></figure>

Return the crate after the turn and the falling. It has as many rows as the original had columns, and as many columns as the original had rows.

## Constraints

- `1 <= m, n <= 500`, where the original crate has `m` rows and `n` columns
- Each cell is `#`, `*` or `.`
