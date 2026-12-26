Some pieces stand in a row. Each piece is either `A` or `B`, and the row is given as the string `colors`.

Alice and Bob take turns, and Alice goes first.

- On her turn, Alice removes one `A` that has an `A` directly on both sides.
- On his turn, Bob removes one `B` that has a `B` directly on both sides.

The two pieces at the ends of the row can never be removed. After a removal the gap closes, so the pieces on either side become neighbours. A player who can't remove a piece on their turn loses.

<figure data-figure="question"></figure>

Return `true` if Alice wins when both players play as well as they can, and `false` if Bob wins.

## Constraints

- `1 <= colors.length <= 10^5`
- `colors` contains only the characters `'A'` and `'B'`
