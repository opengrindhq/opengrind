Two players take turns on a row of `+` and `-` signs. On a turn, a player picks two neighbouring `+` signs and turns both into `-`. A player who cannot move loses.

Given the row `current_state`, return every row that one move can produce. You may return them in any order. If no move is possible, return an empty list.

## Constraints

- `1 <= len(current_state) <= 500`
- `current_state` contains only `+` and `-` characters.
