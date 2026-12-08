Alice and Bob play a game with a row of `n` stones. Stone `i` has the value `stones[i]`.

Alice moves first, and the players take turns. On a turn, the player removes any one stone that is still in the row. The running total starts at 0 and grows by the value of each stone removed.

The player whose removal makes the running total divisible by 3 loses. If the row empties without that happening, Bob wins.

Assume both players play as well as they can. Give `true` when Alice is the winner, and `false` when Bob is.

## Constraints

- `1 <= stones.length <= 10^5`
- `1 <= stones[i] <= 10^4`
