A game has a leaderboard: a list of scores, from highest to lowest. You are also given one player's game scores, one for each round, from lowest to highest.

Rank each game score against the leaderboard. The highest score has rank 1. Equal scores share a rank, and the next lower score takes the very next rank. So the rank of a game score is one more than the number of **different** leaderboard scores above it.

<figure data-figure="question"></figure>

Each round is judged on its own: a game score is never added to the leaderboard. Return one rank per round, in the same order as the game scores.

## Constraints

- `1 <= leaderboard.length <= 10^4`
- `1 <= scores.length <= 10^3`
- `0 <= leaderboard[i] <= 10^9` and `0 <= scores[i] <= 10^9`
- `leaderboard` is sorted from highest to lowest and may repeat values.
- `scores` is sorted from lowest to highest and may repeat values.
