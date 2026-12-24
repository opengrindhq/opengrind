Build a scoreboard that keeps each player's points.

Implement the class `Leaderboard`:

- `Leaderboard()` starts with no players.
- `addScore(playerId, score)` adds `score` to that player's points. A player who is not on the board yet joins with zero points first.
- `top(K)` returns the combined points of the `K` players with the most points.
- `reset(playerId)` sets that player's points back to zero. The player stays on the board.

The picture below lists the calls of the first example, in order. Under each call is what it is given.

<figure data-figure="question"></figure>

## Constraints

- `1 <= playerId <= 10000`
- `1 <= score <= 100`
- `1 <= K`, and `K` is at most the number of players on the board.
- `reset` is only called for a player who is on the board.
- At most 1000 calls are made to `addScore`, `top` and `reset` together.
