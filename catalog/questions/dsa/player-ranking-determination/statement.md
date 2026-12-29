There are `n` players, numbered from `0` to `n - 1`. In match `i`, player `winners[i]` beats player `losers[i]`.

A win puts the winner ahead of the loser. This carries along a chain of any length: if A beats B and B beats C, then A is ahead of C, even if they never met.

A player's rank is **known** when, for every other player, the results show which of the two is ahead.

Return how many players have a known rank. A player on their own has a known rank.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
- `0 <= winners.length == losers.length <= n * (n - 1) / 2`, so there may be no matches.
- `0 <= winners[i], losers[i] < n`, and `winners[i] != losers[i]`.
- Each pair of players meets at most once.
- The wins never form a cycle.
