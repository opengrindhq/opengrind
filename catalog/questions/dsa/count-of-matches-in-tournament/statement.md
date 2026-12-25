A cup has `n` teams. They play in rounds until one team, the champion, is left. In each match two teams play: the winner moves on to the next round, and the loser is out of the cup.

- If a round starts with an even number of teams, every team is paired with another, and each pair plays one match.
- If it starts with an odd number, one team picked by lot gets a **bye**: it moves on without playing. The other teams are paired off, and each pair plays one match.

<figure data-figure="question"></figure>

Given `n`, return the total number of matches played in the whole cup. A cup with one team plays no matches.

## Constraints

- `1 <= n <= 200`
