You get a row of positions, given as the array `forts`. Positions count from 0. Each entry is one of three kinds:

- `1` is a fort under your command.
- `-1` is an empty spot with no fort.
- `0` is an enemy fort.

<figure data-figure="question"></figure>

You make one move. Pick one of your forts, at position `i`, and move its army to an empty spot, at position `j`. The army can go left or right, but every position strictly between `i` and `j` must hold an enemy fort. The move captures all of those enemy forts.

Return the most enemy forts one move can capture. If no move is possible, return `0`.

## Constraints

- `1 <= forts.length <= 1000`
- `-1 <= forts[i] <= 1`
