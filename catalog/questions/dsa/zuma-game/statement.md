You have a row of colored balls and a few more balls in your hand. Each ball is red (`R`), yellow (`Y`), blue (`B`), green (`G`) or white (`W`).

On each turn, take one ball from your hand and insert it into the row: between two balls, or at either end. Then clear the row:

1. If three or more balls of one color stand together, remove that whole group. The balls on its two sides now touch.
2. Repeat until no such group is left.

<figure data-figure="question"></figure>

Return the fewest balls you must insert to empty the row. Return `-1` if your hand can't empty it.

## Constraints

- `1 <= board.length <= 16`
- `1 <= hand.length <= 5`
- `board` and `hand` hold only the letters `R`, `Y`, `B`, `G` and `W`. Letters may repeat.
- `board` starts with no three balls of one color together.
