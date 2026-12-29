A board has 15 columns and 15 rows. Square (x, y) is in column x and row y, and both run from 1 to 15.

A counter starts on one square. Two players, First and Second, take turns moving it, and First goes first. The player to move picks one of four jumps:

- `x - 2` and `y + 1`
- `x - 2` and `y - 1`
- `x + 1` and `y - 2`
- `x - 1` and `y - 2`

<figure data-figure="question"></figure>

A jump is legal only if it lands on the board. A player who has no legal jump loses.

You get two lists, `xs` and `ys`. Each square (`xs[i]`, `ys[i]`) starts a separate game, and the same square may appear more than once. For each one, return `"First"` if First can win however Second plays, and `"Second"` if not. Keep the answers in the order of the input.

## Constraints

- `1 <= len(xs) <= 5000`
- `len(ys)` equals `len(xs)`
- `1 <= xs[i] <= 15` and `1 <= ys[i] <= 15` for every `i`
