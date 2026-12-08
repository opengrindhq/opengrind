The senate has two parties, Radiant and Dire. You are given a string `senate` where each character is one senator's party: `'R'` for Radiant and `'D'` for Dire. Senator `i` belongs to the party named by `senate[i]`.

The vote runs in rounds. In each round, every senator who still has a vote takes a turn, in order from the first senator in the string to the last. Senators who have lost their vote are skipped. On his turn, a senator does exactly one of these:

- **Ban a senator.** He picks another senator who still has a vote, and that senator loses his vote now and in every later round.
- **Declare victory.** If every senator who still has a vote belongs to his party, he declares his party the winner, and the vote ends.

Assume every senator plays the best move for his own party. Return the party that wins, as the string `"Radiant"` or `"Dire"`.

## Constraints

- `1 <= senate.length <= 10^4`
- `senate[i]` is `'R'` or `'D'`.
