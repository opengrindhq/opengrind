Two players each have a string of moves. Each move is one of `R` (rock), `P` (paper) or `S` (scissors).

Rock beats scissors, scissors beats paper, and paper beats rock. Two equal moves are a draw and score nothing for either player.

The players play `k` games one after another. In game number 0 each player uses the first move of their own string, in game 1 the second move, and so on. When a player runs past the end of their string, their next move is the first move of the string again.

Return the number of games won by the first player and the number won by the second player, as a list of two integers in that order.

## Constraints

- `0 <= k <= 10^12`
- `1 <= len(first) <= 100` and `1 <= len(second) <= 100`
- Each string uses only the letters `R`, `P` and `S`
