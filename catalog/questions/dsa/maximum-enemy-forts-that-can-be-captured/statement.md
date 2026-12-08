You get a row of positions, given as the array `forts`. Positions count from 0. Each entry is one of three kinds:

- `1` is a fort under your command.
- `-1` is an empty spot with no fort.
- `0` is an enemy fort.

You pick one of your forts, at position `i`, and move your army to an empty spot, at position `j`. The army can move in either direction, but every position strictly between `i` and `j` must hold an enemy fort. Each enemy fort on the way is captured.

Return the most enemy forts one such move can capture. If no move is possible, or you command no fort, return `0`.

## Constraints

- `1 <= forts.length <= 1000`
- `-1 <= forts[i] <= 1`
