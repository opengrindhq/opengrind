Alice and Bob play a game with a row of piles. Each pile has an integer value, and a value may be negative.

Alice moves first, then the two take turns. On a turn, a player takes 1, 2 or 3 piles from the front of the row that are still left (all of them, if fewer than that remain). A player must take at least one pile while any remain. A player's score is the sum of the values of the piles that player has taken. The game ends when every pile has been taken.

Both players try to finish with a higher score than the other. Each plays as well as they can, which means a player who cannot win still prefers a tie to a loss.

Given `values`, return `"Alice"` if Alice finishes with the higher score, `"Bob"` if Bob does, or `"Tie"` if the two scores are equal.

## Constraints

- `1 <= values.length <= 5 * 10^4`
- `-1000 <= values[i] <= 1000`
