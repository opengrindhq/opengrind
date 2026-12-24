A line of `n` dominoes stands upright. The string `dominoes` says what happens to each one at the start: `L` means it is pushed left, `R` means it is pushed right, and `.` means it is left standing.

<figure data-figure="question"></figure>

Every second, each falling domino pushes the domino next to it, in the direction it falls. A standing domino pushed from one side falls that way.

A standing domino pushed from both sides in the same second stays standing, because the two pushes cancel out. A domino that is falling or has fallen never changes direction.

Return the line once nothing else falls, as a string of the same length: `L` or `R` for each fallen domino, and `.` for each one still standing.

## Constraints

- `1 <= dominoes.length <= 10^5`
- `dominoes[i]` is `'L'`, `'R'` or `'.'`
