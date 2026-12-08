Two players play a game on a string `current_state` that holds only the characters `+` and `-`.

The players take turns. On a turn, a player picks two neighbouring `+` characters and turns both into `-`. A player who has no such pair on their turn cannot move and loses.

The first player moves first. Given the starting string, return `true` if the first player can force a win no matter how the second player plays, and `false` otherwise.

## Constraints

- `1 <= current_state.length <= 60`
- `current_state[i]` is either `+` or `-`.
