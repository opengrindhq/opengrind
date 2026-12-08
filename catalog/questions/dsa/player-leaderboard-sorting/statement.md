A game keeps a list of players. Player `i` has the name `names[i]` and the score `scores[i]`.

Build the leaderboard. Order the players by score, highest first. When two players have the same score, the one whose name comes first in alphabetical order goes first.

Return one string per player, in that order, in the form "name score": the name, one space, then the score.

## Constraints

- `1 <= names.length <= 100000`
- `scores.length` equals `names.length`
- Each name has 1 to 10 lowercase English letters. Names may repeat.
- `0 <= scores[i] <= 10000`
