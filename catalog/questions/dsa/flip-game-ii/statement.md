Two players play a game on a string `current_state`, which holds only the characters `+` and `-`.

They take turns, and the first player moves first. On a turn, a player picks two `+` characters that stand side by side and turns both into `-`. A player who has no such pair on their turn loses.

<figure data-figure="question"></figure>

Return `true` if the first player can force a win, however the second player plays. Otherwise return `false`.

## Constraints

- `1 <= current_state.length <= 60`
- `current_state[i]` is either `+` or `-`.
