Every voter ranks the same teams, from best to worst. A vote is a string with one letter for each team: the first letter is that voter's first place, the second letter is second place, and so on. `votes` holds one string for each voter.

Put the teams in their final order by this rule:

- The team with more first places goes ahead.
- If two teams tie on first places, the one with more second places goes ahead. If they still tie, compare third places, and so on.
- If they tie at every place, the letter that comes first in the alphabet goes ahead.

<figure data-figure="question"></figure>

Return all the teams in their final order, as one string.

## Constraints

- `1 <= votes.length <= 1000`
- `1 <= votes[i].length <= 26`
- Each team is one uppercase letter.
- Every vote holds the same teams, each exactly once.
