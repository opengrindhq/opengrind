A row of pieces stands in a line. Each piece is either `A` or `B`, and the row is given as the string `colors`.

Alice and Bob take turns, and Alice starts. On her turn, Alice removes one piece that is `A` and has `A` on both sides. On his turn, Bob removes one piece that is `B` and has `B` on both sides. The pieces at either end of the row can never be removed. A player who has no legal removal on their turn loses.

Return `true` if Alice wins when both players play as well as they can, and `false` if Bob wins.

## Constraints

- `1 <= colors.length <= 10^5`
- `colors` contains only the characters `'A'` and `'B'`
