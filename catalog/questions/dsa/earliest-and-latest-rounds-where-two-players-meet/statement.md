`n` players stand in a row, numbered 1 to `n` from front to back. A round works like this. The player at position `i` from the front plays the player at position `i` from the back, and the winner goes on to the next round. If the row has an odd number of players, the player in the middle goes on without a game.

The players who go on keep their original order in the next row.

Two players, `first_player` and `second_player`, win every game they play, except against each other. When two other players meet, either one can win.

Return a list of two numbers: the earliest round and the latest round in which `first_player` and `second_player` play each other. Rounds are numbered from 1.

## Constraints

- `2 <= n <= 28`
- `1 <= first_player < second_player <= n`
