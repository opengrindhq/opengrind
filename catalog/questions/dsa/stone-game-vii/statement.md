Alice and Bob play a game with a row of stones. Stone `i` is worth `stones[i]` points. Alice goes first, and then they take turns.

On a turn, the player removes the stone at the left end or the stone at the right end of the row. The player then scores the total value of the stones still left in the row. The game ends when no stones are left.

Alice wants her score minus Bob's score to be as large as possible. Bob wants it to be as small as possible. Both play the best they can.

Return Alice's score minus Bob's score when both play this way.

## Constraints

- `2 <= stones.length <= 1000`
- `1 <= stones[i] <= 1000`
