There are `n` players, numbered from 0 to `n - 1`. Each match is between two different players, and each pair of players plays at most once. In match `i`, player `winners[i]` beats player `losers[i]`.

A player's rank is known when, for every other player, the results show which of the two finishes ahead. A result shows this directly when the two players met. It also shows it through a chain of wins: if A beat B and B beat C, then A is ahead of C.

Return how many players have a known rank.

## Constraints

- `1 <= n <= 100`
- `0 <= winners.length == losers.length <= n * (n - 1) / 2`
- `0 <= winners[i], losers[i] < n`, and `winners[i] != losers[i]`
- Each pair of players appears in at most one match.
- The results contain no cycle of wins.
