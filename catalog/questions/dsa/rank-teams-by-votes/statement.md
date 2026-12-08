Every voter ranks all the teams, from best to worst. Each voter's ranking is given as one string, where the first letter is that voter's first choice, the second letter is the second choice, and so on.

Each team is a single uppercase letter. Every voter ranks the same set of teams, so each string uses every team exactly once.

Rank the teams by this rule. A team with more first-place votes comes first. If two teams have the same number of first-place votes, compare their second-place votes, then their third-place votes, and so on. If the teams are still tied after every position, put them in alphabetical order.

Return all the teams in their final order, as one string.

## Constraints

- `1 <= votes.length <= 1000`
- `1 <= votes[i].length <= 26`
- Every vote has the same length.
- Each vote uses uppercase letters, and no letter appears twice in one vote.
- Every team in `votes[0]` appears in every vote.
