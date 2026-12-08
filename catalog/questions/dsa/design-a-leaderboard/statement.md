Build a scoreboard that tracks points for each player.

Implement the class `Leaderboard`:

- `Leaderboard()` starts with an empty scoreboard.
- `addScore(playerId, score)` raises the points of `playerId` by `score`. Someone new to the board starts from zero before the points are added.
- `top(K)` gives back the combined points of the `K` strongest players.
- `reset(playerId)` brings the points of `playerId` down to zero. The player stays listed.

## Constraints

- `1 <= playerId <= 10000`
- `1 <= K <= 10000`, and `K` is at most the number of players on the board. Players are never removed, so this holds once a player has been added.
- `1 <= score <= 100`
- `reset` is only called for a player who has been added before.
- At most 1000 calls are made in total.
