Alice and Bob play a game with a row of stones. Stone `i` has the value `stones[i]`, and values may repeat.

Alice moves first, and the players take turns. On a turn, the player removes any one stone that is still in the row. The running total starts at 0 and grows by the value of each stone removed.

A player whose removal makes the running total divisible by 3 loses at once. If the row empties without that happening, Bob wins.

Both players play as well as they can. Return `true` if Alice wins, and `false` if Bob wins.

<figure data-figure="question"></figure>

## Constraints

- `1 <= stones.length <= 10^5`
- `1 <= stones[i] <= 10^4`
