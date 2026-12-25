Alice and Bob play a game with a row of piles. Each pile has an integer value, which may be negative.

Alice moves first, then they take turns. On a turn, a player must take the first 1, 2 or 3 piles still in the row, or fewer if fewer are left. The game ends when every pile has been taken.

<figure data-figure="question"></figure>

A player's score is the sum of the values of the piles they took. The higher score wins. Both players play as well as they can: each wants to win, and prefers a tie to a loss.

Given `values`, return `"Alice"` if Alice wins, `"Bob"` if Bob wins, or `"Tie"` if the scores are equal.

## Constraints

- `1 <= values.length <= 5 * 10^4`
- `-1000 <= values[i] <= 1000`
