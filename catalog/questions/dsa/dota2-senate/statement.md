The senate has two parties, Radiant and Dire. The string `senate` gives each senator's party: `senate[i]` is `'R'` when senator `i` is Radiant and `'D'` when he is Dire.

The vote runs in rounds. In each round, the senators who still have a vote take turns, from the first in the string to the last. On his turn, a senator does one of these:

- **Ban a senator.** Another senator loses his vote at once, for the rest of this round and every later one.
- **Declare victory.** If every senator who still has a vote is from his party, he declares that party the winner, and the vote ends.

Every senator plays the best move for his own party. Return the party that wins, as the string `"Radiant"` or `"Dire"`.

The picture shows the senators of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= senate.length <= 10^4`
- `senate[i]` is `'R'` or `'D'`.
