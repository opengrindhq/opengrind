Two players each bowl the same number of turns, `n`. In each turn a player knocks down some pins, from 0 to 10. The pins come as two lists, one for each player.

A turn scores its pins. It scores double if that same player knocked down all 10 pins in either of the two turns just before it. Only the player's own turns matter, and a turn is doubled at most once.

Add up each player's turn scores, then return:

- `1` if player 1 has the higher total,
- `2` if player 2 has the higher total,
- `0` if the two totals are equal.

## Constraints

- `player1.length == player2.length`
- `1 <= n <= 1000`
- `0 <= pins <= 10` for every turn of both players
