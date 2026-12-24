Two players play a game with a row of piles of stones. The number of piles is even, and pile `i` holds `piles[i]` stones.

They take turns, and the first player starts. On each turn, a player takes one whole pile from either end of the row. The game ends when no piles are left.

<figure data-figure="question"></figure>

The player with more stones at the end wins. The total number of stones is odd, so there is never a tie.

Both players play as well as they can. Return `true` if the first player wins, and `false` if the second player wins.

## Constraints

- `2 <= piles.length <= 500`
- `piles.length` is even.
- `1 <= piles[i] <= 500`
- The sum of `piles` is odd.
