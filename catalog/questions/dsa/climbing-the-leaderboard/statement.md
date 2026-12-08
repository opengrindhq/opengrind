You are given a leaderboard of a game as a list of scores, from highest to lowest. You are also given a player's game scores, one for each round, in order from lowest to highest.

Each round is judged on its own against the same leaderboard. The highest score is rank 1. Players with equal scores share a rank, and the next lower score takes the rank right after them. So the rank of a game score is one more than the number of different leaderboard scores above it.

Return one rank per round, in the same order as the game scores.

## Constraints

- `1 <= leaderboard.length <= 10^4`
- `1 <= scores.length <= 10^3`
- `0 <= leaderboard[i] <= 10^9` and `0 <= scores[i] <= 10^9`
- `leaderboard` is sorted from highest to lowest and may repeat values.
- `scores` is sorted from lowest to highest and may repeat values.
