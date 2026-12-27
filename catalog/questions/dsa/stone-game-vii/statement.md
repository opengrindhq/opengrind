Alice and Bob play a game with a row of stones. Stone `i` is worth `stones[i]` points. Alice goes first, and then they take turns.

On a turn, the player removes the stone at the left end or the right end of the row. The player then scores the total value of the stones still in the row, not the stone they took.

<figure data-figure="question"></figure>

The game ends when no stones are left, so whoever takes the last stone scores 0 for it.

Alice wants her score minus Bob's score to be as large as possible. Bob wants it to be as small as possible. Both play as well as they can.

Return Alice's score minus Bob's score when both play this way.

## Constraints

- `2 <= stones.length <= 1000`
- `1 <= stones[i] <= 1000`
