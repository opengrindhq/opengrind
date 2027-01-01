`n` players stand in a row, numbered 1 to `n` from front to back. They play a knockout in rounds.

In each round, the player `i` places from the front plays the player `i` places from the back. The winner goes on to the next round, and the loser is out. If the row has an odd number of players, the one in the middle goes on without a game.

The players who go on line up again in their original order.

Two players, `first_player` and `second_player`, win every game against anyone else. When two other players meet, either one can win.

The picture below shows the first round for 7 players, with players 2 and 4 chosen.

<figure data-figure="question"></figure>

Return a list of two numbers: the earliest and the latest round in which `first_player` and `second_player` can play each other. Rounds are numbered from 1.

## Constraints

- `2 <= n <= 28`
- `1 <= first_player < second_player <= n`
