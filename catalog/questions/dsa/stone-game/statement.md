Two players, the first and the second, play a game with a row of piles of stones. The row has an even number of piles, and pile `i` holds `piles[i]` stones.

The players take turns, and the first player goes first. On a turn, a player takes the whole pile at either end of the row. The game ends when no piles are left. The player who holds more stones at the end wins. The total number of stones is odd, so the two players can never tie.

Both players play as well as they can. Return `true` if the first player wins, and `false` if the second player wins.

## Constraints

- `2 <= piles.length <= 500`
- `piles.length` is even.
- `1 <= piles[i] <= 500`
- The sum of `piles` is odd.
